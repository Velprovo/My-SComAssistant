using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SComAssistant.Models;
using SComAssistant.Services;
using SComAssistant.Utils;

namespace SComAssistant
{
    public partial class Form1 : Form
    {
        private const int WmDeviceChange = 0x0219;
        private const int DbtDeviceArrival = 0x8000;
        private const int DbtDeviceRemoveComplete = 0x8004;
        private const int DbtDevNodesChanged = 0x0007;

        private const int FrameGapMilliseconds = 35;
        private const int MaxDisplayChars = 200000;
        private const int TrimChars = 50000;
        private const int MaxRawBufferBytes = 10 * 1024 * 1024;
        private const int MaxHistoryCount = 20;

        private static readonly Color AccentColor = Color.FromArgb(37, 99, 235);
        private static readonly Color AccentHoverColor = Color.FromArgb(29, 78, 216);
        private static readonly Color AccentPressedColor = Color.FromArgb(30, 64, 175);
        private static readonly Color DisconnectColor = Color.FromArgb(220, 38, 38);
        private static readonly Color DisconnectHoverColor = Color.FromArgb(185, 28, 28);
        private static readonly Color DisconnectPressedColor = Color.FromArgb(153, 27, 27);
        private static readonly Color ConnectedColor = Color.FromArgb(5, 150, 105);
        private static readonly Color ConnectedBadgeFill = Color.FromArgb(236, 253, 245);
        private static readonly Color ConnectedBadgeBorder = Color.FromArgb(167, 243, 208);
        private static readonly Color DisconnectedBadgeFill = Color.FromArgb(241, 245, 249);
        private static readonly Color DisconnectedBadgeBorder = Color.FromArgb(226, 232, 240);
        private static readonly Color InputBorderNormal = Color.FromArgb(203, 213, 225);
        private static readonly Color MutedColor = Color.FromArgb(100, 116, 139);
        private static readonly Color StatusOkColor = Color.FromArgb(5, 150, 105);
        private static readonly Color StatusWarnColor = Color.FromArgb(180, 83, 9);
        private static readonly Color StatusErrorColor = Color.FromArgb(220, 38, 38);

        private static readonly Color LogRxColor = Color.FromArgb(30, 41, 59);
        private static readonly Color LogTxColor = Color.FromArgb(29, 78, 216);
        private static readonly Color LogAutoTxColor = Color.FromArgb(5, 150, 105);
        private static readonly Color LogMetaColor = Color.FromArgb(120, 132, 148);
        private static readonly Color LogTranslateOkColor = Color.FromArgb(15, 118, 110);
        private static readonly Color LogTranslateWarnColor = Color.FromArgb(180, 83, 9);

        private const int MaxProtocolLogRows = 500;
        private static readonly string[] ProtocolChecksumShortNames =
        {
            "无", "CRC16低", "CRC16高", "CCITT", "XOR8", "SUM8", "LRC", "CRC32"
        };
        private static readonly string[] ProtocolDataTypeNames =
        {
            "uint8", "int8", "uint16", "int16", "uint32", "int32", "float32", "hex", "ascii", "bit"
        };

        private enum LogSource
        {
            None,
            Rx,
            Tx,
            AutoTx
        }

        private readonly AppConfigStore configStore = new AppConfigStore();
        private readonly SerialSession serialSession = new SerialSession();
        private readonly AutoReplyEngine autoReplyEngine = new AutoReplyEngine();
        private readonly WaveformParser waveformParser = new WaveformParser();
        private readonly ProtocolParser protocolParser = new ProtocolParser();
        private readonly MemoryStream rawRxBuffer = new MemoryStream();
        private readonly List<AutoReplyTemplateConfig> replyTemplates = new List<AutoReplyTemplateConfig>();
        private readonly List<ProtocolRuleConfig> protocolRules = new List<ProtocolRuleConfig>();
        private readonly List<ProtocolParseResult> protocolLogEntries = new List<ProtocolParseResult>();
        private readonly List<ChecksumResult> currentChecksumResults = new List<ChecksumResult>();
        private readonly List<string> sendHistory = new List<string>();

        private AppConfig appConfig;
        private Encoding currentEncoding = Encoding.UTF8;
        private Decoder currentDecoder;
        private Decoder plotDecoder;
        private DateTime lastRxTimestamp = DateTime.MinValue;
        private LogSource lastLogSource = LogSource.None;
        private bool atLineStart = true;
        private bool isDisplayPaused;
        private bool isPlotPaused;
        private bool loadingTemplateFrames;
        private bool loadingProtocolFields;
        private bool applyingHistorySelection;
        private bool applyingConfig;
        private int selectedTemplateIndex = -1;
        private int selectedProtocolRuleIndex = -1;
        private long lastDisplayedRx = -1;
        private long lastDisplayedTx = -1;
        private CancellationTokenSource batchSendCts;

        public Form1()
        {
            InitializeComponent();
            var appIcon = LoadApplicationIcon();
            if (appIcon != null)
                Icon = appIcon;
            ApplyGridHeaderAlignments();
            currentDecoder = currentEncoding.GetDecoder();
            plotDecoder = currentEncoding.GetDecoder();

            serialSession.RawDataReceived += OnSerialRawDataReceived;
            serialSession.ConnectionLost += OnSerialConnectionLost;
            autoReplyEngine.FrameSent += OnAutoReplyFrameSent;
            autoReplyEngine.SendError += OnAutoReplySendError;
            autoReplyEngine.RuleMatched += OnAutoReplyRuleMatched;

            appConfig = configStore.Load();
            ApplyConfigToUi(appConfig);

            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
        }

        internal static Icon LoadApplicationIcon()
        {
            try
            {
                var asm = System.Reflection.Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream("SComAssistant.Assets.app.ico"))
                {
                    if (stream != null)
                        return new Icon(stream);
                }
            }
            catch
            {
            }
            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            RefreshPorts(appConfig != null ? appConfig.PortName : null);
            ApplyWindowAndToolsState();
            UpdateByteCountDisplay(true);
            UpdateControlLineAvailability();
            uiFlushTimer.Start();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            uiFlushTimer.Stop();
            periodicSendTimer.Stop();
            portDebounceTimer.Stop();

            StopBatchSend();
            autoReplyEngine.Stop();

            try
            {
                SaveSelectedTemplateFramesQuietly();
                SaveSelectedProtocolFieldsQuietly();
                SaveConfigFromUi();
            }
            catch
            {
                // Avoid blocking window close due to config write error
            }

            serialSession.RawDataReceived -= OnSerialRawDataReceived;
            serialSession.ConnectionLost -= OnSerialConnectionLost;
            autoReplyEngine.FrameSent -= OnAutoReplyFrameSent;
            autoReplyEngine.SendError -= OnAutoReplySendError;
            autoReplyEngine.RuleMatched -= OnAutoReplyRuleMatched;

            autoReplyEngine.Dispose();
            serialSession.Dispose();
            rawRxBuffer.Dispose();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WmDeviceChange)
            {
                var eventCode = m.WParam.ToInt32();
                if (eventCode == DbtDeviceArrival || eventCode == DbtDeviceRemoveComplete || eventCode == DbtDevNodesChanged)
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        portDebounceTimer.Stop();
                        portDebounceTimer.Start();
                    }
                }
            }
        }

        #region Config Load & Save

        private void ApplyConfigToUi(AppConfig config)
        {
            applyingConfig = true;
            try
            {
                config.EnsureDefaults();

                baudSelector.Text = config.BaudRate;
                SelectComboValue(dataBitsSelector, config.DataBits, "8");
                SelectComboValue(stopBitsSelector, config.StopBits, "1");
                paritySelector.SelectedIndex = ClampIndex(config.ParityIndex, paritySelector.Items.Count, 0);

                noFlowToggle.Checked = !config.UseRtsCts;
                rtsFlowToggle.Checked = config.UseRtsCts;
                dtrToggle.Checked = config.DtrEnable;
                rtsLineToggle.Checked = config.RtsEnable;

                hexReceiveToggle.Checked = config.HexReceive;
                timestampToggle.Checked = config.ShowTimestamp;
                showTxEchoToggle.Checked = config.ShowTxEcho;
                wordWrapToggle.Checked = config.WordWrap;
                receiveBox.WordWrap = config.WordWrap;

                SelectComboValue(encodingSelector, config.EncodingName, "UTF-8");
                UpdateActiveEncoding();

                hexSendToggle.Checked = config.HexSend;
                lineEndingSelector.SelectedIndex = ClampIndex(config.LineEndingIndex, lineEndingSelector.Items.Count, 0);
                checksumModeSelector.SelectedIndex = ClampIndex(config.ChecksumModeIndex, checksumModeSelector.Items.Count, 0);
                SelectComboValue(plotPointsSelector, config.PlotMaxPoints.ToString(), "500");
                waveformPlot.MaxPoints = config.PlotMaxPoints;
                timerIntervalInput.Value = ClampDecimal(config.TimerIntervalMs, timerIntervalInput.Minimum, timerIntervalInput.Maximum);
                periodicSendTimer.Interval = (int)timerIntervalInput.Value;
                batchIntervalInput.Value = ClampDecimal(config.BatchIntervalMs, batchIntervalInput.Minimum, batchIntervalInput.Maximum);
                sendBox.Text = config.LastSendText ?? string.Empty;

                sendHistory.Clear();
                if (config.SendHistory != null)
                {
                    foreach (var item in config.SendHistory)
                    {
                        if (!string.IsNullOrEmpty(item) && !sendHistory.Contains(item) && sendHistory.Count < MaxHistoryCount)
                            sendHistory.Add(item);
                    }
                }
                RefreshSendHistoryDropdown();

                LoadQuickCommandsIntoGrid(config.QuickCommands);
                LoadReplyTemplatesIntoGrid(config.ReplyTemplates);
                protocolDisplayModeSelector.SelectedIndex = ClampIndex(config.ProtocolDisplayMode, protocolDisplayModeSelector.Items.Count, 0);
                protocolEnableToggle.Checked = config.ProtocolEnabled;
                LoadProtocolRulesIntoGrid(config.ProtocolRules);
            }
            finally
            {
                applyingConfig = false;
            }
        }

        private void ApplyWindowAndToolsState()
        {
            if (appConfig == null)
                return;

            var workingArea = Screen.FromControl(this).WorkingArea;
            if (appConfig.WindowWidth >= MinimumSize.Width && appConfig.WindowHeight >= MinimumSize.Height)
            {
                var targetWidth = Math.Min(appConfig.WindowWidth, workingArea.Width);
                var targetHeight = Math.Min(appConfig.WindowHeight, workingArea.Height);
                Size = new Size(targetWidth, targetHeight);
            }

            toolsTabControl.SelectedIndex = ClampIndex(appConfig.ActiveToolsTabIndex, toolsTabControl.TabCount, 0);
            SetToolsPanelExpanded(appConfig.ToolsExpanded);
        }

        private void SaveConfigFromUi()
        {
            var selectedPort = GetSelectedPortItem();
            var bounds = WindowState == FormWindowState.Normal ? Size : RestoreBounds.Size;

            var config = new AppConfig
            {
                PortName = selectedPort != null ? selectedPort.PortName : string.Empty,
                BaudRate = baudSelector.Text.Trim(),
                DataBits = Convert.ToString(dataBitsSelector.SelectedItem) ?? "8",
                StopBits = Convert.ToString(stopBitsSelector.SelectedItem) ?? "1",
                ParityIndex = Math.Max(0, paritySelector.SelectedIndex),
                UseRtsCts = rtsFlowToggle.Checked,
                DtrEnable = dtrToggle.Checked,
                RtsEnable = rtsLineToggle.Checked,
                HexReceive = hexReceiveToggle.Checked,
                ShowTimestamp = timestampToggle.Checked,
                ShowTxEcho = showTxEchoToggle.Checked,
                WordWrap = wordWrapToggle.Checked,
                EncodingName = Convert.ToString(encodingSelector.SelectedItem) ?? "UTF-8",
                HexSend = hexSendToggle.Checked,
                LineEndingIndex = Math.Max(0, lineEndingSelector.SelectedIndex),
                ChecksumModeIndex = Math.Max(0, checksumModeSelector.SelectedIndex),
                PlotMaxPoints = waveformPlot.MaxPoints,
                TimerIntervalMs = (int)timerIntervalInput.Value,
                BatchIntervalMs = (int)batchIntervalInput.Value,
                LastSendText = sendBox.Text,
                SendHistory = new List<string>(sendHistory),
                WindowWidth = bounds.Width,
                WindowHeight = bounds.Height,
                ToolsExpanded = !utilitySplit.Panel2Collapsed,
                ActiveToolsTabIndex = Math.Max(0, toolsTabControl.SelectedIndex),
                ReplyTemplates = CloneReplyTemplates(replyTemplates),
                QuickCommands = ReadQuickCommandsFromGrid(),
                ProtocolEnabled = protocolEnableToggle.Checked,
                ProtocolDisplayMode = Math.Max(0, protocolDisplayModeSelector.SelectedIndex),
                ProtocolRules = CloneProtocolRules(protocolRules),
                AiProviderPreset = appConfig != null ? appConfig.AiProviderPreset : "DeepSeek",
                AiBaseUrl = appConfig != null ? appConfig.AiBaseUrl : "https://api.deepseek.com/v1",
                AiModel = appConfig != null ? appConfig.AiModel : "deepseek-chat",
                AiApiKeyProtected = appConfig != null ? appConfig.AiApiKeyProtected : string.Empty
            };

            appConfig = config;
            configStore.Save(config);
        }

        #endregion

        #region Status & Layout Helpers

        private void SetStatus(string message, Color color)
        {
            if (IsDisposed)
                return;
            readyLabel.Text = "●  " + message;
            readyLabel.ForeColor = color;
        }

        private void MoreToolsButton_Click(object sender, EventArgs e)
        {
            SetToolsPanelExpanded(utilitySplit.Panel2Collapsed);
        }

        private void ApplyGridHeaderAlignments()
        {
            quickEnabledColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            quickHexColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            quickSendActionColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            templateEnabledColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            templateAsciiColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            templateHitCountColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            templateHitCountColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            checksumApplyColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolRuleEnabledColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolRuleDirColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolRuleLenColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolFieldOffsetColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolFieldLenColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolFieldEndianColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolLogDirColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolLogCrcColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolLogDirColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            protocolLogCrcColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void SetToolsPanelExpanded(bool expand)
        {
            if (expand)
            {
                var availableWidth = utilitySplit.ClientSize.Width - utilitySplit.SplitterWidth;
                if (availableWidth > utilitySplit.Panel1MinSize + utilitySplit.Panel2MinSize)
                {
                    var sideWidth = Math.Min(376, availableWidth - utilitySplit.Panel1MinSize);
                    sideWidth = Math.Max(utilitySplit.Panel2MinSize, sideWidth);
                    utilitySplit.SplitterDistance = availableWidth - sideWidth;
                }
                utilitySplit.Panel2Collapsed = false;
                moreToolsButton.Text = "收起工具  ◂";
            }
            else
            {
                utilitySplit.Panel2Collapsed = true;
                moreToolsButton.Text = "更多工具  ▸";
            }
        }

        private static void SelectComboValue(ComboBox combo, string value, string fallback)
        {
            if (!string.IsNullOrEmpty(value) && combo.Items.Contains(value))
            {
                combo.SelectedItem = value;
                return;
            }
            if (!string.IsNullOrEmpty(fallback) && combo.Items.Contains(fallback))
            {
                combo.SelectedItem = fallback;
                return;
            }
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        private static int ClampIndex(int value, int count, int fallback)
        {
            if (count <= 0)
                return -1;
            if (value < 0 || value >= count)
                return fallback;
            return value;
        }

        private static decimal ClampDecimal(int value, decimal min, decimal max)
        {
            var d = new decimal(value);
            if (d < min) return min;
            if (d > max) return max;
            return d;
        }

        #endregion

        #region Port Discovery & Connection Management

        private SerialPortItem GetSelectedPortItem()
        {
            return portSelector.SelectedItem as SerialPortItem;
        }

        private void RefreshPorts(string preferredPortName = null)
        {
            var current = GetSelectedPortItem();
            var keepPort = !string.IsNullOrWhiteSpace(preferredPortName)
                ? preferredPortName
                : (current != null ? current.PortName : string.Empty);

            var ports = SerialPortCatalog.GetAvailablePorts();
            portSelector.BeginUpdate();
            try
            {
                portSelector.Items.Clear();
                foreach (var item in ports)
                    portSelector.Items.Add(item);

                UpdatePortDropDownWidth(ports);

                if (!string.IsNullOrEmpty(keepPort))
                {
                    var matchIndex = ports.FindIndex(p => string.Equals(p.PortName, keepPort, StringComparison.OrdinalIgnoreCase));
                    if (matchIndex >= 0)
                    {
                        portSelector.SelectedIndex = matchIndex;
                        return;
                    }
                }

                if (portSelector.Items.Count > 0)
                    portSelector.SelectedIndex = 0;
            }
            finally
            {
                portSelector.EndUpdate();
            }

            if (serialSession.IsOpen)
            {
                var openPort = serialSession.CurrentPortName;
                var stillExists = ports.Any(p => string.Equals(p.PortName, openPort, StringComparison.OrdinalIgnoreCase));
                if (!stillExists)
                    HandleUnexpectedDisconnect("串口 " + openPort + " 已断开（设备已移除）");
            }
        }

        private void UpdatePortDropDownWidth(List<SerialPortItem> ports)
        {
            var maxWidth = Math.Max(portSelector.Width, 210);
            if (ports != null)
            {
                foreach (var item in ports)
                {
                    var measured = TextRenderer.MeasureText(item.DisplayName, portSelector.Font).Width + 28;
                    if (measured > maxWidth)
                        maxWidth = measured;
                }
            }
            portSelector.DropDownWidth = Math.Min(maxWidth, 360);
        }

        private void PortDebounceTimer_Tick(object sender, EventArgs e)
        {
            portDebounceTimer.Stop();
            var countBefore = portSelector.Items.Count;
            var openPort = serialSession.IsOpen ? serialSession.CurrentPortName : null;
            RefreshPorts(openPort);
            if (!serialSession.IsOpen && portSelector.Items.Count != countBefore)
                SetStatus("串口列表已更新（当前可用 " + portSelector.Items.Count + " 个）", StatusOkColor);
        }

        private void RefreshPortsButton_Click(object sender, EventArgs e)
        {
            RefreshPorts();
            SetStatus("串口列表已刷新（可用 " + portSelector.Items.Count + " 个）", StatusOkColor);
        }

        private void DefaultConfigButton_Click(object sender, EventArgs e)
        {
            SetDefaultSerialConfiguration();
            SetStatus("已恢复默认串口参数（115200 8N1）", StatusOkColor);
        }

        private void SetDefaultSerialConfiguration()
        {
            baudSelector.Text = "115200";
            SelectComboValue(dataBitsSelector, "8", "8");
            SelectComboValue(stopBitsSelector, "1", "1");
            paritySelector.SelectedIndex = 0;
            noFlowToggle.Checked = true;
            dtrToggle.Checked = false;
            rtsLineToggle.Checked = false;
        }

        private void FlowControl_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlLineAvailability();
        }

        private void UpdateControlLineAvailability()
        {
            rtsLineToggle.Enabled = !rtsFlowToggle.Checked;
        }

        private void DtrToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (applyingConfig)
                return;
            serialSession.DtrEnable = dtrToggle.Checked;
            if (serialSession.IsOpen)
                SetStatus("DTR 已切换为 " + (dtrToggle.Checked ? "高" : "低"), StatusOkColor);
        }

        private void RtsLineToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (applyingConfig)
                return;
            if (!rtsFlowToggle.Checked)
            {
                serialSession.RtsEnable = rtsLineToggle.Checked;
                if (serialSession.IsOpen)
                    SetStatus("RTS 已切换为 " + (rtsLineToggle.Checked ? "高" : "低"), StatusOkColor);
            }
        }

        private void ToggleConnection(object sender, EventArgs e)
        {
            if (serialSession.IsOpen)
            {
                CloseConnection();
                SetStatus("串口已关闭", MutedColor);
                return;
            }

            var portItem = GetSelectedPortItem();
            if (portItem == null)
            {
                SetStatus("未发现可用串口，请连接设备后点击刷新", StatusWarnColor);
                MessageBox.Show(this, "未发现可用串口，请检查设备连接后刷新串口列表。", "无法打开串口", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int baudRate;
            if (!int.TryParse(baudSelector.Text.Trim(), out baudRate) || baudRate <= 0)
            {
                SetStatus("波特率无效，请输入大于 0 的整数", StatusWarnColor);
                MessageBox.Show(this, "请输入大于 0 的整数波特率，例如 115200。", "波特率无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                baudSelector.Focus();
                return;
            }

            try
            {
                var stopBitsText = Convert.ToString(stopBitsSelector.SelectedItem) ?? "1";
                var stopBits = stopBitsText == "2" ? StopBits.Two : stopBitsText == "1.5" ? StopBits.OnePointFive : StopBits.One;
                var parity = paritySelector.SelectedIndex == 1 ? Parity.Odd : paritySelector.SelectedIndex == 2 ? Parity.Even : Parity.None;
                var handshake = rtsFlowToggle.Checked ? Handshake.RequestToSend : Handshake.None;

                autoReplyEngine.CancelPending();
                serialSession.ClearReceiveQueue();
                ResetDecoderState();

                serialSession.Open(new SerialConnectionOptions
                {
                    PortName = portItem.PortName,
                    BaudRate = baudRate,
                    DataBits = int.Parse(Convert.ToString(dataBitsSelector.SelectedItem) ?? "8"),
                    StopBits = stopBits,
                    Parity = parity,
                    Handshake = handshake,
                    DtrEnable = dtrToggle.Checked,
                    RtsEnable = rtsLineToggle.Checked
                });

                SetConnectionState(true, portItem.DisplayName);
                SetStatus("已打开 " + portItem.PortName + "（" + baudRate + "）", StatusOkColor);
            }
            catch (Exception ex)
            {
                SetStatus("串口打开失败：" + ex.Message, StatusErrorColor);
                MessageBox.Show(this, "串口打开失败：" + ex.Message, "串口错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CloseConnection()
        {
            StopPeriodicSend();
            StopBatchSend();
            autoReplyEngine.CancelPending();
            serialSession.Close();
            SetConnectionState(false, null);
        }

        private void HandleUnexpectedDisconnect(string message)
        {
            CloseConnection();
            SetStatus(message, StatusWarnColor);
            RefreshPorts();
        }

        private void OnSerialConnectionLost(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke((MethodInvoker)delegate
            {
                if (!IsDisposed)
                    HandleUnexpectedDisconnect(message);
            });
        }

        private void SetConnectionState(bool connected, string displayName)
        {
            connectButton.Text = connected ? "关闭串口" : "打开串口";
            if (connected)
                connectButton.SetPalette(DisconnectColor, DisconnectHoverColor, DisconnectPressedColor, Color.White, Color.Transparent, 0f);
            else
                connectButton.SetPalette(AccentColor, AccentHoverColor, AccentPressedColor, Color.White, Color.Transparent, 0f);

            defaultConfigButton.Enabled = !connected;
            refreshPortsButton.Enabled = !connected;
            portSelector.Enabled = !connected;
            baudSelector.Enabled = !connected;
            dataBitsSelector.Enabled = !connected;
            stopBitsSelector.Enabled = !connected;
            paritySelector.Enabled = !connected;
            noFlowToggle.Enabled = !connected;
            rtsFlowToggle.Enabled = !connected;
            UpdateControlLineAvailability();

            if (connected)
            {
                connectionStatusBadge.FillColor = ConnectedBadgeFill;
                connectionStatusBadge.BorderColor = ConnectedBadgeBorder;
                connectionStatus.BackColor = ConnectedBadgeFill;
                connectionStatus.Text = "●  已连接 · " + (string.IsNullOrEmpty(displayName) ? serialSession.CurrentPortName : displayName);
                connectionStatus.ForeColor = ConnectedColor;
            }
            else
            {
                connectionStatusBadge.FillColor = DisconnectedBadgeFill;
                connectionStatusBadge.BorderColor = DisconnectedBadgeBorder;
                connectionStatus.BackColor = DisconnectedBadgeFill;
                connectionStatus.Text = "●  未连接";
                connectionStatus.ForeColor = MutedColor;
            }
        }

        #endregion

        #region Receive Engine & Display

        private void OnSerialRawDataReceived(byte[] data)
        {
            autoReplyEngine.Feed(data);
        }

        private void EncodingSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateActiveEncoding();
        }

        private void UpdateActiveEncoding()
        {
            var name = Convert.ToString(encodingSelector.SelectedItem) ?? "UTF-8";
            if (string.Equals(name, "GBK", StringComparison.OrdinalIgnoreCase))
                currentEncoding = Encoding.GetEncoding("GBK");
            else if (string.Equals(name, "ASCII", StringComparison.OrdinalIgnoreCase))
                currentEncoding = Encoding.ASCII;
            else
                currentEncoding = Encoding.UTF8;

            ResetDecoderState();
        }

        private void ResetDecoderState()
        {
            currentDecoder = currentEncoding.GetDecoder();
            plotDecoder = currentEncoding.GetDecoder();
            waveformParser.Reset();
            protocolParser.Reset();
        }

        private void WordWrapToggle_CheckedChanged(object sender, EventArgs e)
        {
            receiveBox.WordWrap = wordWrapToggle.Checked;
        }

        private void PauseDisplayButton_Click(object sender, EventArgs e)
        {
            isDisplayPaused = !isDisplayPaused;
            if (isDisplayPaused)
            {
                pauseDisplayButton.Text = "恢复显示";
                pauseDisplayButton.SetPalette(
                    Color.FromArgb(255, 251, 235),
                    Color.FromArgb(254, 243, 199),
                    Color.FromArgb(253, 230, 138),
                    StatusWarnColor,
                    Color.FromArgb(252, 211, 77),
                    1f);
                SetStatus("已暂停显示（后台继续接收并计入缓存）", StatusWarnColor);
            }
            else
            {
                pauseDisplayButton.Text = "暂停显示";
                pauseDisplayButton.SetPalette(
                    Color.White,
                    Color.FromArgb(241, 245, 249),
                    Color.FromArgb(226, 232, 240),
                    Color.FromArgb(71, 85, 105),
                    InputBorderNormal,
                    1f);
                SetStatus("已恢复显示", StatusOkColor);
            }
        }

        private void ClearReceiveButton_Click(object sender, EventArgs e)
        {
            receiveBox.Clear();
            rawRxBuffer.SetLength(0);
            lastLogSource = LogSource.None;
            lastRxTimestamp = DateTime.MinValue;
            atLineStart = true;
            ResetDecoderState();
            SetStatus("接收区已清空", StatusOkColor);
        }

        private void ResetCountersButton_Click(object sender, EventArgs e)
        {
            serialSession.ResetCounters();
            UpdateByteCountDisplay(true);
            SetStatus("收发字节计数已归零", StatusOkColor);
        }

        private void CopyMenuItem_Click(object sender, EventArgs e)
        {
            if (receiveBox.SelectionLength > 0)
                receiveBox.Copy();
        }

        private void SelectAllMenuItem_Click(object sender, EventArgs e)
        {
            receiveBox.SelectAll();
        }

        private void SaveLogButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "保存接收日志";
                dialog.Filter = "文本日志 (*.txt)|*.txt|日志文件 (*.log)|*.log|原始接收二进制 (*.bin)|*.bin";
                dialog.FileName = "SComLog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    if (dialog.FilterIndex == 3 || dialog.FileName.EndsWith(".bin", StringComparison.OrdinalIgnoreCase))
                    {
                        File.WriteAllBytes(dialog.FileName, rawRxBuffer.ToArray());
                        SetStatus("已导出原始二进制：" + rawRxBuffer.Length + " 字节", StatusOkColor);
                    }
                    else
                    {
                        File.WriteAllText(dialog.FileName, receiveBox.Text, Encoding.UTF8);
                        SetStatus("已保存文本日志：" + Path.GetFileName(dialog.FileName), StatusOkColor);
                    }
                }
                catch (Exception ex)
                {
                    SetStatus("保存日志失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "保存日志失败：" + ex.Message, "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UiFlushTimer_Tick(object sender, EventArgs e)
        {
            UpdateByteCountDisplay(false);

            var batch = new List<SerialDataChunk>();
            SerialDataChunk chunk;
            while (serialSession.TryDequeueReceived(out chunk))
            {
                batch.Add(chunk);
                AppendRawRxBuffer(chunk.Data);
            }

            if (batch.Count == 0)
            {
                if (protocolEnableToggle.Checked)
                {
                    var flushed = protocolParser.FlushRxTimeout(DateTime.Now, FrameGapMilliseconds);
                    if (flushed.Count > 0)
                        HandleProtocolParseResults(flushed, !isDisplayPaused);
                }
                return;
            }

            List<ProtocolParseResult> rxProtocolResults = null;
            if (protocolEnableToggle.Checked)
            {
                rxProtocolResults = new List<ProtocolParseResult>();
                for (var r = 0; r < batch.Count; r++)
                {
                    var parsed = protocolParser.FeedRx(batch[r].Data, batch[r].Timestamp, FrameGapMilliseconds);
                    if (parsed.Count > 0)
                        rxProtocolResults.AddRange(parsed);
                }
            }

            if (plotEnableToggle.Checked && !isPlotPaused)
            {
                for (var p = 0; p < batch.Count; p++)
                {
                    var plotText = DecodeBytesWithDecoder(batch[p].Data, ref plotDecoder);
                    if (plotText.Length == 0)
                        continue;

                    var samples = waveformParser.FeedText(plotText);
                    for (var s = 0; s < samples.Count; s++)
                        waveformPlot.AddSample(samples[s].Values, samples[s].Labels);
                }
            }

            if (isDisplayPaused)
            {
                if (rxProtocolResults != null && rxProtocolResults.Count > 0)
                    HandleProtocolParseResults(rxProtocolResults, false);
                return;
            }

            var showTimestamp = timestampToggle.Checked;
            var showTags = showTxEchoToggle.Checked;
            var isHex = hexReceiveToggle.Checked;
            var metaBuffer = new StringBuilder();
            var dataBuffer = new StringBuilder();

            Action flushPendingBuffers = delegate
            {
                if (metaBuffer.Length > 0)
                {
                    AppendColoredText(metaBuffer.ToString(), LogMetaColor);
                    metaBuffer.Clear();
                }
                if (dataBuffer.Length > 0)
                {
                    AppendColoredText(dataBuffer.ToString(), LogRxColor);
                    dataBuffer.Clear();
                }
            };

            for (var i = 0; i < batch.Count; i++)
            {
                var item = batch[i];
                var startNewFrame = lastLogSource != LogSource.Rx
                                    || lastRxTimestamp == DateTime.MinValue
                                    || (item.Timestamp - lastRxTimestamp).TotalMilliseconds > FrameGapMilliseconds;

                if (startNewFrame && (showTimestamp || showTags || lastLogSource != LogSource.Rx))
                {
                    flushPendingBuffers();
                    if (!atLineStart)
                        metaBuffer.Append(Environment.NewLine);
                    if (showTimestamp)
                        metaBuffer.Append('[').Append(item.Timestamp.ToString("HH:mm:ss.fff")).Append("] ");
                    if (showTags)
                        metaBuffer.Append("[RX] ");
                    atLineStart = false;
                }

                if (isHex)
                {
                    dataBuffer.Append(HexCodec.Format(item.Data, 0, item.Data.Length, true));
                    atLineStart = false;
                }
                else
                {
                    var text = DecodeBytesStreaming(item.Data);
                    if (text.Length > 0)
                    {
                        dataBuffer.Append(text);
                        atLineStart = text.EndsWith("\n");
                    }
                }

                lastRxTimestamp = item.Timestamp;
                lastLogSource = LogSource.Rx;
            }

            flushPendingBuffers();
            if (rxProtocolResults != null && rxProtocolResults.Count > 0)
                HandleProtocolParseResults(rxProtocolResults, true);
            TrimReceiveBoxIfNeeded();
            ScrollReceiveToEnd();
        }

        private string DecodeBytesStreaming(byte[] bytes)
        {
            return DecodeBytesWithDecoder(bytes, ref currentDecoder);
        }

        private string DecodeBytesWithDecoder(byte[] bytes, ref Decoder decoder)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            if (decoder == null)
                decoder = currentEncoding.GetDecoder();

            var charCount = decoder.GetCharCount(bytes, 0, bytes.Length, false);
            if (charCount <= 0)
                return string.Empty;

            var chars = new char[charCount];
            var decoded = decoder.GetChars(bytes, 0, bytes.Length, chars, 0, false);
            return new string(chars, 0, decoded);
        }

        private void AppendRawRxBuffer(byte[] data)
        {
            if (data == null || data.Length == 0)
                return;

            var remaining = MaxRawBufferBytes - (int)rawRxBuffer.Length;
            if (remaining <= 0)
                return;

            var toWrite = Math.Min(remaining, data.Length);
            rawRxBuffer.Write(data, 0, toWrite);
        }

        private void AppendEchoEntry(LogSource source, byte[] data, string tag)
        {
            if (!showTxEchoToggle.Checked || isDisplayPaused || data == null || data.Length == 0)
                return;

            var meta = new StringBuilder();
            if (!atLineStart)
                meta.Append(Environment.NewLine);
            if (timestampToggle.Checked)
                meta.Append('[').Append(DateTime.Now.ToString("HH:mm:ss.fff")).Append("] ");
            meta.Append('[').Append(tag).Append("] ");

            var body = hexReceiveToggle.Checked
                ? HexCodec.Format(data, 0, data.Length, true)
                : currentEncoding.GetString(data);

            var bodyColor = source == LogSource.AutoTx ? LogAutoTxColor : LogTxColor;
            AppendColoredText(meta.ToString(), LogMetaColor);
            AppendColoredText(body, bodyColor);

            atLineStart = body.EndsWith("\n");
            lastLogSource = source;
            TrimReceiveBoxIfNeeded();
            ScrollReceiveToEnd();
        }

        private void AppendColoredText(string text, Color color)
        {
            if (string.IsNullOrEmpty(text))
                return;

            receiveBox.SelectionStart = receiveBox.TextLength;
            receiveBox.SelectionLength = 0;
            receiveBox.SelectionColor = color;
            receiveBox.AppendText(text);
        }

        private void TrimReceiveBoxIfNeeded()
        {
            if (receiveBox.TextLength <= MaxDisplayChars)
                return;

            receiveBox.ReadOnly = false;
            receiveBox.Select(0, TrimChars);
            receiveBox.SelectedText = string.Empty;
            receiveBox.ReadOnly = true;
        }

        private void ScrollReceiveToEnd()
        {
            receiveBox.SelectionStart = receiveBox.TextLength;
            receiveBox.ScrollToCaret();
        }

        private void UpdateByteCountDisplay(bool force)
        {
            var rx = serialSession.RxBytes;
            var tx = serialSession.TxBytes;
            if (!force && rx == lastDisplayedRx && tx == lastDisplayedTx)
                return;

            lastDisplayedRx = rx;
            lastDisplayedTx = tx;
            byteCountLabel.Text = "RX: " + rx + " B   TX: " + tx + " B";
        }

        #endregion

        #region Send, History, Periodic Send

        private byte[] BuildPayload(string text, bool isHex, int lineEndingIndex)
        {
            byte[] payload;
            if (isHex)
            {
                payload = HexCodec.Parse(text);
            }
            else
            {
                var ending = string.Empty;
                if (lineEndingIndex == 1)
                    ending = "\r\n";
                else if (lineEndingIndex == 2)
                    ending = "\n";
                else if (lineEndingIndex == 3)
                    ending = "\r";

                payload = currentEncoding.GetBytes((text ?? string.Empty) + ending);
            }

            if (payload.Length > 0 && checksumModeSelector.SelectedIndex > 0)
                payload = ChecksumCalculator.AppendChecksum(payload, (ChecksumMode)checksumModeSelector.SelectedIndex);

            return payload;
        }

        private bool SendPayload(byte[] payload, string historyText, bool recordHistory, bool showDialogOnError)
        {
            if (!serialSession.IsOpen)
            {
                SetStatus("请先打开串口再发送数据", StatusWarnColor);
                if (showDialogOnError)
                    MessageBox.Show(this, "请先打开串口再发送数据。", "尚未连接", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (payload == null || payload.Length == 0)
                return false;

            try
            {
                serialSession.Write(payload);
                AppendEchoEntry(LogSource.Tx, payload, "TX");
                UpdateByteCountDisplay(true);

                if (protocolEnableToggle.Checked)
                {
                    var parsedTx = protocolParser.ParseSingleFrame(payload, "TX", DateTime.Now);
                    if (parsedTx != null)
                        HandleProtocolParseResults(new List<ProtocolParseResult> { parsedTx }, !isDisplayPaused && showTxEchoToggle.Checked);
                }

                if (recordHistory && !string.IsNullOrEmpty(historyText))
                    AddSendHistory(historyText);

                return true;
            }
            catch (Exception ex)
            {
                SetStatus("数据发送失败：" + ex.Message, StatusErrorColor);
                if (showDialogOnError)
                    MessageBox.Show(this, "数据发送失败：" + ex.Message, "发送错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void SendData(object sender, EventArgs e)
        {
            SendCurrentInput(true);
        }

        private bool SendCurrentInput(bool showDialogOnError)
        {
            if (sendBox.TextLength == 0)
                return false;

            try
            {
                var payload = BuildPayload(sendBox.Text, hexSendToggle.Checked, lineEndingSelector.SelectedIndex);
                if (payload.Length == 0)
                    return false;

                return SendPayload(payload, sendBox.Text, true, showDialogOnError);
            }
            catch (Exception ex)
            {
                SetStatus("发送格式错误：" + ex.Message, StatusWarnColor);
                if (showDialogOnError)
                    MessageBox.Show(this, ex.Message, "发送数据无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void SendBox_Enter(object sender, EventArgs e)
        {
            sendBoxHost.BorderColor = AccentColor;
            sendBoxHost.Invalidate();
        }

        private void SendBox_Leave(object sender, EventArgs e)
        {
            sendBoxHost.BorderColor = InputBorderNormal;
            sendBoxHost.Invalidate();
        }

        private void SendBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                SendCurrentInput(true);
            }
        }

        private void HexSendToggle_CheckedChanged(object sender, EventArgs e)
        {
            lineEndingSelector.Enabled = !hexSendToggle.Checked;
        }

        private void AddSendHistory(string text)
        {
            var existing = sendHistory.IndexOf(text);
            if (existing == 0)
                return;
            if (existing > 0)
                sendHistory.RemoveAt(existing);

            sendHistory.Insert(0, text);
            while (sendHistory.Count > MaxHistoryCount)
                sendHistory.RemoveAt(sendHistory.Count - 1);

            RefreshSendHistoryDropdown();
        }

        private void RefreshSendHistoryDropdown()
        {
            applyingHistorySelection = true;
            try
            {
                sendHistorySelector.BeginUpdate();
                sendHistorySelector.Items.Clear();
                foreach (var item in sendHistory)
                    sendHistorySelector.Items.Add(item.Replace("\r", "↵").Replace("\n", " "));
                sendHistorySelector.SelectedIndex = -1;
            }
            finally
            {
                sendHistorySelector.EndUpdate();
                applyingHistorySelection = false;
            }
        }

        private void SendHistorySelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (applyingHistorySelection || sendHistorySelector.SelectedIndex < 0)
                return;
            if (sendHistorySelector.SelectedIndex >= sendHistory.Count)
                return;

            sendBox.Text = sendHistory[sendHistorySelector.SelectedIndex];
            sendBox.SelectionStart = sendBox.TextLength;
            sendBox.Focus();
        }

        private void TimerSendToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (applyingConfig)
                return;

            if (!timerSendToggle.Checked)
            {
                periodicSendTimer.Stop();
                SetStatus("定时发送已停止", MutedColor);
                return;
            }

            if (!serialSession.IsOpen)
            {
                timerSendToggle.Checked = false;
                SetStatus("请先打开串口再启用定时发送", StatusWarnColor);
                return;
            }

            if (sendBox.TextLength == 0)
            {
                timerSendToggle.Checked = false;
                SetStatus("发送区为空，无法启动定时发送", StatusWarnColor);
                return;
            }

            periodicSendTimer.Interval = (int)timerIntervalInput.Value;
            periodicSendTimer.Start();
            SetStatus("定时发送已启动（每 " + periodicSendTimer.Interval + " ms）", StatusOkColor);
        }

        private void TimerIntervalInput_ValueChanged(object sender, EventArgs e)
        {
            periodicSendTimer.Interval = (int)timerIntervalInput.Value;
        }

        private void PeriodicSendTimer_Tick(object sender, EventArgs e)
        {
            if (!serialSession.IsOpen || !SendCurrentInput(false))
                StopPeriodicSend();
        }

        private void StopPeriodicSend()
        {
            periodicSendTimer.Stop();
            if (timerSendToggle.Checked)
                timerSendToggle.Checked = false;
        }

        #endregion

        #region Quick Commands Tab

        private void LoadQuickCommandsIntoGrid(List<QuickCommandConfig> commands)
        {
            quickCommandsGrid.Rows.Clear();
            if (commands == null)
                return;

            foreach (var cmd in commands)
            {
                if (cmd == null)
                    continue;
                quickCommandsGrid.Rows.Add(cmd.Enabled, cmd.Name ?? string.Empty, cmd.IsHex, cmd.Payload ?? string.Empty);
            }
        }

        private List<QuickCommandConfig> ReadQuickCommandsFromGrid()
        {
            quickCommandsGrid.EndEdit();
            var list = new List<QuickCommandConfig>(quickCommandsGrid.Rows.Count);
            foreach (DataGridViewRow row in quickCommandsGrid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                list.Add(new QuickCommandConfig
                {
                    Enabled = Convert.ToBoolean(row.Cells[0].Value ?? false),
                    Name = Convert.ToString(row.Cells[1].Value) ?? string.Empty,
                    IsHex = Convert.ToBoolean(row.Cells[2].Value ?? false),
                    Payload = Convert.ToString(row.Cells[3].Value) ?? string.Empty
                });
            }
            return list;
        }

        private void AddQuickCmdButton_Click(object sender, EventArgs e)
        {
            var index = quickCommandsGrid.Rows.Add(false, "指令 " + (quickCommandsGrid.Rows.Count + 1), false, "");
            quickCommandsGrid.ClearSelection();
            quickCommandsGrid.Rows[index].Selected = true;
            quickCommandsGrid.CurrentCell = quickCommandsGrid.Rows[index].Cells[3];
            quickCommandsGrid.BeginEdit(true);
        }

        private void RemoveQuickCmdButton_Click(object sender, EventArgs e)
        {
            if (quickCommandsGrid.SelectedRows.Count == 0)
                return;

            var row = quickCommandsGrid.SelectedRows[0];
            if (!row.IsNewRow)
                quickCommandsGrid.Rows.Remove(row);
        }

        private void MoveUpQuickCmdButton_Click(object sender, EventArgs e)
        {
            MoveQuickCommandRow(-1);
        }

        private void MoveDownQuickCmdButton_Click(object sender, EventArgs e)
        {
            MoveQuickCommandRow(1);
        }

        private void MoveQuickCommandRow(int delta)
        {
            if (quickCommandsGrid.SelectedRows.Count == 0)
                return;

            quickCommandsGrid.EndEdit();
            var index = quickCommandsGrid.SelectedRows[0].Index;
            var target = index + delta;
            if (target < 0 || target >= quickCommandsGrid.Rows.Count)
                return;

            var row = quickCommandsGrid.Rows[index];
            var values = new object[]
            {
                row.Cells[0].Value,
                row.Cells[1].Value,
                row.Cells[2].Value,
                row.Cells[3].Value
            };

            quickCommandsGrid.Rows.RemoveAt(index);
            quickCommandsGrid.Rows.Insert(target, values);
            quickCommandsGrid.ClearSelection();
            quickCommandsGrid.Rows[target].Selected = true;
        }

        private void QuickCommandsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != quickSendActionColumn.Index)
                return;

            quickCommandsGrid.EndEdit();
            var row = quickCommandsGrid.Rows[e.RowIndex];
            var name = Convert.ToString(row.Cells[1].Value) ?? string.Empty;
            var isHex = Convert.ToBoolean(row.Cells[2].Value ?? false);
            var text = Convert.ToString(row.Cells[3].Value) ?? string.Empty;

            if (string.IsNullOrEmpty(text))
            {
                SetStatus("快捷指令“" + name + "”内容为空", StatusWarnColor);
                return;
            }

            try
            {
                var payload = BuildPayload(text, isHex, isHex ? 0 : lineEndingSelector.SelectedIndex);
                if (SendPayload(payload, text, true, true))
                    SetStatus("已发送快捷指令：" + name, StatusOkColor);
            }
            catch (Exception ex)
            {
                SetStatus("快捷指令格式错误：" + ex.Message, StatusWarnColor);
                MessageBox.Show(this, ex.Message, "快捷指令无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BatchSendButton_Click(object sender, EventArgs e)
        {
            if (batchSendCts != null)
            {
                StopBatchSend();
                SetStatus("已停止顺序发送", MutedColor);
                return;
            }

            if (!serialSession.IsOpen)
            {
                SetStatus("请先打开串口再执行顺序发送", StatusWarnColor);
                return;
            }

            var items = ReadQuickCommandsFromGrid()
                .Where(c => c.Enabled && !string.IsNullOrEmpty(c.Payload))
                .ToList();

            if (items.Count == 0)
            {
                SetStatus("请先勾选至少一条非空快捷指令", StatusWarnColor);
                return;
            }

            var lineEndingIndex = lineEndingSelector.SelectedIndex;
            var checksumMode = checksumModeSelector.SelectedIndex > 0
                ? (ChecksumMode)checksumModeSelector.SelectedIndex
                : ChecksumMode.None;
            var intervalMs = (int)batchIntervalInput.Value;
            var cts = new CancellationTokenSource();
            batchSendCts = cts;
            batchSendButton.Text = "停止批量";
            batchSendButton.SetPalette(DisconnectColor, DisconnectHoverColor, DisconnectPressedColor, Color.White, Color.Transparent, 0f);
            SetStatus("正在顺序发送 " + items.Count + " 条快捷指令...", StatusOkColor);

            Task.Run(async delegate
            {
                try
                {
                    for (var i = 0; i < items.Count; i++)
                    {
                        cts.Token.ThrowIfCancellationRequested();
                        var cmd = items[i];
                        byte[] payload;
                        if (cmd.IsHex)
                        {
                            payload = HexCodec.Parse(cmd.Payload);
                        }
                        else
                        {
                            var ending = lineEndingIndex == 1 ? "\r\n" : lineEndingIndex == 2 ? "\n" : lineEndingIndex == 3 ? "\r" : string.Empty;
                            payload = currentEncoding.GetBytes(cmd.Payload + ending);
                        }

                        if (payload.Length > 0 && checksumMode != ChecksumMode.None)
                            payload = ChecksumCalculator.AppendChecksum(payload, checksumMode);

                        if (!serialSession.IsOpen)
                            break;

                        serialSession.Write(payload);

                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke((MethodInvoker)delegate
                            {
                                if (!IsDisposed)
                                {
                                    AppendEchoEntry(LogSource.Tx, payload, "TX");
                                    UpdateByteCountDisplay(true);
                                }
                            });
                        }

                        if (i < items.Count - 1)
                            await Task.Delay(intervalMs, cts.Token).ConfigureAwait(false);
                    }

                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke((MethodInvoker)delegate
                        {
                            if (!IsDisposed && !cts.IsCancellationRequested)
                                SetStatus("顺序发送完成（共 " + items.Count + " 条）", StatusOkColor);
                        });
                    }
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception ex)
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke((MethodInvoker)delegate
                        {
                            if (!IsDisposed)
                                SetStatus("顺序发送中断：" + ex.Message, StatusErrorColor);
                        });
                    }
                }
                finally
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke((MethodInvoker)delegate
                        {
                            if (batchSendCts == cts)
                            {
                                batchSendCts = null;
                                batchSendButton.Text = "顺序发送勾选";
                                batchSendButton.SetPalette(AccentColor, AccentHoverColor, AccentPressedColor, Color.White, Color.Transparent, 0f);
                            }
                            cts.Dispose();
                        });
                    }
                    else
                    {
                        cts.Dispose();
                    }
                }
            });
        }

        private void StopBatchSend()
        {
            var cts = batchSendCts;
            if (cts == null)
                return;

            try { cts.Cancel(); } catch { }
            batchSendCts = null;
            batchSendButton.Text = "顺序发送勾选";
            batchSendButton.SetPalette(AccentColor, AccentHoverColor, AccentPressedColor, Color.White, Color.Transparent, 0f);
        }

        #endregion

        #region Auto-Reply Tab & Import/Export

        private void LoadReplyTemplatesIntoGrid(List<AutoReplyTemplateConfig> templates)
        {
            loadingTemplateFrames = true;
            try
            {
                replyTemplates.Clear();
                templatesGrid.Rows.Clear();
                replyFramesGrid.Rows.Clear();
                selectedTemplateIndex = -1;

                if (templates == null || templates.Count == 0)
                {
                    templates = new List<AutoReplyTemplateConfig>
                    {
                        new AutoReplyTemplateConfig
                        {
                            Name = "模板 1",
                            Enabled = true,
                            TriggerText = "11 22",
                            Frames = new List<AutoReplyFrameConfig>
                            {
                                new AutoReplyFrameConfig { DelayMilliseconds = 100, HexData = "22 33" }
                            }
                        }
                    };
                }

                foreach (var template in CloneReplyTemplates(templates))
                {
                    replyTemplates.Add(template);
                    templatesGrid.Rows.Add(template.Enabled, template.Name, template.IsAscii, template.TriggerText, "0");
                }

                if (templatesGrid.Rows.Count > 0)
                {
                    selectedTemplateIndex = 0;
                    templatesGrid.ClearSelection();
                    templatesGrid.Rows[0].Selected = true;
                    LoadReplyFrames(replyTemplates[0]);
                }
            }
            finally
            {
                loadingTemplateFrames = false;
            }
        }

        private static List<AutoReplyTemplateConfig> CloneReplyTemplates(List<AutoReplyTemplateConfig> source)
        {
            var list = new List<AutoReplyTemplateConfig>();
            if (source == null)
                return list;

            foreach (var tpl in source)
            {
                if (tpl == null)
                    continue;
                var clone = new AutoReplyTemplateConfig
                {
                    Name = tpl.Name ?? string.Empty,
                    Enabled = tpl.Enabled,
                    IsAscii = tpl.IsAscii,
                    TriggerText = tpl.TriggerText ?? string.Empty,
                    Frames = new List<AutoReplyFrameConfig>()
                };
                if (tpl.Frames != null)
                {
                    foreach (var frame in tpl.Frames)
                    {
                        if (frame == null)
                            continue;
                        clone.Frames.Add(new AutoReplyFrameConfig
                        {
                            DelayMilliseconds = frame.DelayMilliseconds,
                            HexData = frame.HexData ?? string.Empty
                        });
                    }
                }
                list.Add(clone);
            }
            return list;
        }

        private void SaveSelectedTemplateFrames()
        {
            if (loadingTemplateFrames || selectedTemplateIndex < 0 || selectedTemplateIndex >= replyTemplates.Count)
                return;

            templatesGrid.EndEdit();
            replyFramesGrid.EndEdit();
            SyncTemplateRowsToModel();

            var isAscii = replyTemplates[selectedTemplateIndex].IsAscii;
            var frames = new List<AutoReplyFrameConfig>();
            foreach (DataGridViewRow row in replyFramesGrid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var delayText = Convert.ToString(row.Cells[0].Value);
                var dataText = Convert.ToString(row.Cells[1].Value);
                if (string.IsNullOrWhiteSpace(delayText) && string.IsNullOrWhiteSpace(dataText))
                    continue;

                int delay;
                if (!int.TryParse(delayText, out delay) || delay < 0)
                    throw new FormatException("每帧的等待时间必须是大于或等于 0 的毫秒数。");

                if (isAscii)
                {
                    if (string.IsNullOrEmpty(dataText))
                        throw new FormatException("应答文本帧不能为空。");
                    frames.Add(new AutoReplyFrameConfig
                    {
                        DelayMilliseconds = delay,
                        HexData = dataText
                    });
                }
                else
                {
                    var bytes = HexCodec.Parse(dataText);
                    if (bytes.Length == 0)
                        throw new FormatException("应答数据帧不能为空。");

                    frames.Add(new AutoReplyFrameConfig
                    {
                        DelayMilliseconds = delay,
                        HexData = HexCodec.Format(bytes)
                    });
                }
            }

            replyTemplates[selectedTemplateIndex].Frames = frames;
        }

        private void SaveSelectedTemplateFramesQuietly()
        {
            if (loadingTemplateFrames || selectedTemplateIndex < 0 || selectedTemplateIndex >= replyTemplates.Count)
                return;

            templatesGrid.EndEdit();
            replyFramesGrid.EndEdit();
            SyncTemplateRowsToModel();

            var frames = new List<AutoReplyFrameConfig>();
            foreach (DataGridViewRow row in replyFramesGrid.Rows)
            {
                if (row.IsNewRow)
                    continue;
                var delayText = Convert.ToString(row.Cells[0].Value);
                var dataText = Convert.ToString(row.Cells[1].Value);
                if (string.IsNullOrWhiteSpace(delayText) && string.IsNullOrWhiteSpace(dataText))
                    continue;

                int delay;
                if (!int.TryParse(delayText, out delay) || delay < 0)
                    delay = 0;

                frames.Add(new AutoReplyFrameConfig
                {
                    DelayMilliseconds = delay,
                    HexData = (dataText ?? string.Empty).Trim()
                });
            }

            replyTemplates[selectedTemplateIndex].Frames = frames;
        }

        private void SyncTemplateRowsToModel()
        {
            var count = Math.Min(replyTemplates.Count, templatesGrid.Rows.Count);
            for (var i = 0; i < count; i++)
            {
                var row = templatesGrid.Rows[i];
                replyTemplates[i].Enabled = Convert.ToBoolean(row.Cells[0].Value ?? false);
                replyTemplates[i].Name = Convert.ToString(row.Cells[1].Value) ?? string.Empty;
                replyTemplates[i].IsAscii = Convert.ToBoolean(row.Cells[2].Value ?? false);
                replyTemplates[i].TriggerText = Convert.ToString(row.Cells[3].Value) ?? string.Empty;
            }
        }

        private void LoadReplyFrames(AutoReplyTemplateConfig template)
        {
            loadingTemplateFrames = true;
            try
            {
                replyDataColumn.HeaderText = (template != null && template.IsAscii) ? "应答文本" : "应答数据帧 (HEX)";
                replyFramesGrid.Rows.Clear();
                if (template != null && template.Frames != null)
                {
                    foreach (var frame in template.Frames)
                        replyFramesGrid.Rows.Add(frame.DelayMilliseconds.ToString(), frame.HexData ?? string.Empty);
                }
            }
            finally
            {
                loadingTemplateFrames = false;
            }
        }

        private void TemplatesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingTemplateFrames || templatesGrid.SelectedRows.Count == 0)
                return;

            var nextIndex = templatesGrid.SelectedRows[0].Index;
            if (nextIndex == selectedTemplateIndex || nextIndex < 0 || nextIndex >= replyTemplates.Count)
                return;

            try
            {
                SaveSelectedTemplateFrames();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "应答帧设置无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loadingTemplateFrames = true;
                templatesGrid.ClearSelection();
                if (selectedTemplateIndex >= 0 && selectedTemplateIndex < templatesGrid.Rows.Count)
                    templatesGrid.Rows[selectedTemplateIndex].Selected = true;
                loadingTemplateFrames = false;
                return;
            }

            selectedTemplateIndex = nextIndex;
            LoadReplyFrames(replyTemplates[nextIndex]);
        }

        private void TemplatesGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loadingTemplateFrames || e.RowIndex < 0 || e.RowIndex >= replyTemplates.Count)
                return;

            var row = templatesGrid.Rows[e.RowIndex];
            replyTemplates[e.RowIndex].Enabled = Convert.ToBoolean(row.Cells[0].Value ?? false);
            replyTemplates[e.RowIndex].Name = Convert.ToString(row.Cells[1].Value) ?? string.Empty;
            replyTemplates[e.RowIndex].IsAscii = Convert.ToBoolean(row.Cells[2].Value ?? false);
            replyTemplates[e.RowIndex].TriggerText = Convert.ToString(row.Cells[3].Value) ?? string.Empty;

            if (e.RowIndex == selectedTemplateIndex && e.ColumnIndex == 2)
                replyDataColumn.HeaderText = replyTemplates[e.RowIndex].IsAscii ? "应答文本" : "应答数据帧 (HEX)";
        }

        private void TemplatesGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (templatesGrid.IsCurrentCellDirty)
                templatesGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void AddTemplateButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSelectedTemplateFrames();
                var template = new AutoReplyTemplateConfig
                {
                    Name = "模板 " + (replyTemplates.Count + 1),
                    Enabled = true,
                    IsAscii = false,
                    TriggerText = string.Empty,
                    Frames = new List<AutoReplyFrameConfig>()
                };
                replyTemplates.Add(template);
                var index = templatesGrid.Rows.Add(template.Enabled, template.Name, template.IsAscii, template.TriggerText, "0");
                templatesGrid.ClearSelection();
                templatesGrid.Rows[index].Selected = true;
                templatesGrid.CurrentCell = templatesGrid.Rows[index].Cells[1];
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "应答帧设置无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RemoveTemplateButton_Click(object sender, EventArgs e)
        {
            if (templatesGrid.SelectedRows.Count == 0 || replyTemplates.Count <= 1)
                return;

            try
            {
                SaveSelectedTemplateFrames();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "应答帧设置无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var index = templatesGrid.SelectedRows[0].Index;
            replyTemplates.RemoveAt(index);
            selectedTemplateIndex = -1;
            templatesGrid.Rows.RemoveAt(index);
            if (templatesGrid.Rows.Count > 0)
            {
                templatesGrid.Rows[0].Selected = true;
                templatesGrid.CurrentCell = templatesGrid.Rows[0].Cells[1];
            }
        }

        private void AddReplyFrameButton_Click(object sender, EventArgs e)
        {
            var index = replyFramesGrid.Rows.Add("100", "");
            replyFramesGrid.CurrentCell = replyFramesGrid.Rows[index].Cells[1];
            replyFramesGrid.BeginEdit(true);
        }

        private void RemoveReplyFrameButton_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in replyFramesGrid.SelectedRows)
            {
                if (!row.IsNewRow)
                    replyFramesGrid.Rows.Remove(row);
            }
        }

        private void AutoReplyToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (!autoReplyToggle.Checked)
            {
                autoReplyEngine.Stop();
                SetAutoReplyEditingEnabled(true);
                SetStatus("自动应答已关闭", MutedColor);
                return;
            }

            try
            {
                SaveSelectedTemplateFrames();
                ResetTemplateHitCountCells();
                autoReplyEngine.Start(replyTemplates, data =>
                {
                    if (serialSession.IsOpen)
                        serialSession.Write(data);
                }, currentEncoding);
                SetAutoReplyEditingEnabled(false);
                SetStatus("自动应答已启用（HEX 支持 ?? 通配符）", StatusOkColor);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            {
                autoReplyToggle.Checked = false;
                SetStatus("自动应答配置无效：" + ex.Message, StatusWarnColor);
                MessageBox.Show(this, ex.Message + "\r\nHEX 示例：11 ?? 33；勾选“文本”后按文本匹配。", "自动应答设置无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ResetTemplateHitCountCells()
        {
            loadingTemplateFrames = true;
            try
            {
                for (var i = 0; i < templatesGrid.Rows.Count; i++)
                    templatesGrid.Rows[i].Cells[4].Value = "0";
            }
            finally
            {
                loadingTemplateFrames = false;
            }
        }

        private void OnAutoReplyRuleMatched(int templateIndex, long hitCount)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke((MethodInvoker)delegate
            {
                if (!IsDisposed && templateIndex >= 0 && templateIndex < templatesGrid.Rows.Count)
                {
                    loadingTemplateFrames = true;
                    try
                    {
                        templatesGrid.Rows[templateIndex].Cells[4].Value = hitCount.ToString();
                    }
                    finally
                    {
                        loadingTemplateFrames = false;
                    }
                }
            });
        }

        private void SetAutoReplyEditingEnabled(bool enabled)
        {
            templatesGrid.Enabled = enabled;
            replyFramesGrid.Enabled = enabled;
            addTemplateButton.Enabled = enabled;
            removeTemplateButton.Enabled = enabled;
            addReplyFrameButton.Enabled = enabled;
            removeReplyFrameButton.Enabled = enabled;
            importTemplatesButton.Enabled = enabled;
        }

        private void OnAutoReplyFrameSent(string templateName, byte[] data)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke((MethodInvoker)delegate
            {
                if (!IsDisposed)
                {
                    AppendEchoEntry(LogSource.AutoTx, data, "AUTO:" + templateName);
                    UpdateByteCountDisplay(true);

                    if (protocolEnableToggle.Checked)
                    {
                        var parsedAuto = protocolParser.ParseSingleFrame(data, "AUTO", DateTime.Now);
                        if (parsedAuto != null)
                            HandleProtocolParseResults(new List<ProtocolParseResult> { parsedAuto }, !isDisplayPaused && showTxEchoToggle.Checked);
                    }
                }
            });
        }

        private void OnAutoReplySendError(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke((MethodInvoker)delegate
            {
                if (!IsDisposed)
                    SetStatus(message, StatusErrorColor);
            });
        }

        private void ImportTemplatesButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "导入自动应答模板";
                dialog.Filter = "JSON 模板文件 (*.json)|*.json|所有文件 (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var imported = AppConfigStore.ImportReplyTemplates(dialog.FileName);
                    if (imported.Count == 0)
                    {
                        MessageBox.Show(this, "模板文件中没有可导入的模板。", "导入提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    LoadReplyTemplatesIntoGrid(imported);
                    SaveConfigFromUi();
                    SetStatus("已导入 " + imported.Count + " 个自动应答模板", StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("导入模板失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "导入模板失败：" + ex.Message, "导入失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportTemplatesButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSelectedTemplateFramesQuietly();
            }
            catch
            {
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "导出自动应答模板";
                dialog.Filter = "JSON 模板文件 (*.json)|*.json";
                dialog.FileName = "AutoReplyTemplates.json";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    AppConfigStore.ExportReplyTemplates(dialog.FileName, replyTemplates);
                    SetStatus("已导出 " + replyTemplates.Count + " 个自动应答模板", StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("导出模板失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "导出模板失败：" + ex.Message, "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Checksum Calculator Tab

        private void ChecksumInputBox_TextChanged(object sender, EventArgs e)
        {
            RefreshChecksumResults();
        }

        private void RefreshChecksumResults()
        {
            checksumResultsGrid.Rows.Clear();
            currentChecksumResults.Clear();

            var text = checksumInputBox.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                checksumStatusLabel.Text = "输入 HEX 后实时计算，点“填充”写入发送区";
                checksumStatusLabel.ForeColor = MutedColor;
                return;
            }

            try
            {
                var bytes = HexCodec.Parse(text);
                if (bytes.Length == 0)
                {
                    checksumStatusLabel.Text = "输入 HEX 后实时计算，点“填充”写入发送区";
                    checksumStatusLabel.ForeColor = MutedColor;
                    return;
                }

                var results = ChecksumCalculator.ComputeAll(bytes);
                currentChecksumResults.AddRange(results);
                for (var i = 0; i < results.Count; i++)
                    checksumResultsGrid.Rows.Add(results[i].Name, results[i].HexDisplay);

                checksumStatusLabel.Text = "已计算 " + bytes.Length + " 字节（点击“填充”写入发送区）";
                checksumStatusLabel.ForeColor = StatusOkColor;
            }
            catch (Exception ex)
            {
                checksumStatusLabel.Text = ex.Message;
                checksumStatusLabel.ForeColor = StatusWarnColor;
            }
        }

        private void SyncFromSendButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(sendBox.Text))
            {
                SetStatus("发送区为空，无可导入的数据", StatusWarnColor);
                return;
            }

            try
            {
                if (hexSendToggle.Checked)
                {
                    var bytes = HexCodec.Parse(sendBox.Text);
                    checksumInputBox.Text = HexCodec.Format(bytes);
                }
                else
                {
                    var bytes = currentEncoding.GetBytes(sendBox.Text);
                    checksumInputBox.Text = HexCodec.Format(bytes);
                }
                SetStatus("已从发送区导入数据到校验计算器", StatusOkColor);
            }
            catch (Exception ex)
            {
                checksumStatusLabel.Text = ex.Message;
                checksumStatusLabel.ForeColor = StatusWarnColor;
            }
        }

        private void ClearChecksumButton_Click(object sender, EventArgs e)
        {
            checksumInputBox.Clear();
        }

        private void ChecksumResultsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != checksumApplyColumn.Index)
                return;
            if (e.RowIndex >= currentChecksumResults.Count)
                return;

            try
            {
                var inputBytes = HexCodec.Parse(checksumInputBox.Text);
                if (inputBytes.Length == 0)
                    return;

                var chosen = currentChecksumResults[e.RowIndex];
                var fullFrame = ChecksumCalculator.AppendChecksum(inputBytes, chosen.Mode);
                hexSendToggle.Checked = true;
                sendBox.Text = HexCodec.Format(fullFrame);
                SetStatus("已将含 " + chosen.Name + " 校验的帧填入发送区", StatusOkColor);
            }
            catch (Exception ex)
            {
                SetStatus("填充失败：" + ex.Message, StatusErrorColor);
            }
        }

        #endregion

        #region Real-Time Waveform Plotter Tab

        private void PlotPauseButton_Click(object sender, EventArgs e)
        {
            isPlotPaused = !isPlotPaused;
            if (isPlotPaused)
            {
                plotPauseButton.Text = "继续";
                plotPauseButton.SetPalette(
                    Color.FromArgb(255, 251, 235),
                    Color.FromArgb(254, 243, 199),
                    Color.FromArgb(253, 230, 138),
                    StatusWarnColor,
                    Color.FromArgb(252, 211, 77),
                    1f);
                SetStatus("波形绘制已暂停", StatusWarnColor);
            }
            else
            {
                plotPauseButton.Text = "暂停";
                plotPauseButton.SetPalette(
                    Color.White,
                    Color.FromArgb(241, 245, 249),
                    Color.FromArgb(226, 232, 240),
                    Color.FromArgb(71, 85, 105),
                    InputBorderNormal,
                    1f);
                SetStatus("波形绘制已恢复", StatusOkColor);
            }
        }

        private void PlotClearButton_Click(object sender, EventArgs e)
        {
            waveformParser.Reset();
            waveformPlot.Clear();
            SetStatus("波形数据已清空", StatusOkColor);
        }

        private void PlotPointsSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            int points;
            if (int.TryParse(Convert.ToString(plotPointsSelector.SelectedItem), out points))
                waveformPlot.MaxPoints = points;
        }

        private void ExportPlotCsvButton_Click(object sender, EventArgs e)
        {
            if (waveformPlot.SampleCount == 0)
            {
                SetStatus("当前无波形数据可导出", StatusWarnColor);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "导出波形数据为 CSV";
                dialog.Filter = "CSV 文件 (*.csv)|*.csv";
                dialog.FileName = "Waveform_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(dialog.FileName, waveformPlot.ExportCsv(), new UTF8Encoding(true));
                    SetStatus("已导出 " + waveformPlot.SampleCount + " 个采样点到 " + Path.GetFileName(dialog.FileName), StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("导出 CSV 失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "导出 CSV 失败：" + ex.Message, "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Protocol Table & Auto-Translation

        private static List<ProtocolRuleConfig> CloneProtocolRules(List<ProtocolRuleConfig> source)
        {
            var list = new List<ProtocolRuleConfig>();
            if (source == null)
                return list;
            for (var i = 0; i < source.Count; i++)
            {
                if (source[i] != null)
                    list.Add(source[i].Clone());
            }
            return list;
        }

        private static string GetProtocolChecksumShortName(int index)
        {
            if (index >= 0 && index < ProtocolChecksumShortNames.Length)
                return ProtocolChecksumShortNames[index];
            return "无";
        }

        private static int ParseProtocolChecksumShortName(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                for (var i = 0; i < ProtocolChecksumShortNames.Length; i++)
                {
                    if (string.Equals(ProtocolChecksumShortNames[i], text.Trim(), StringComparison.OrdinalIgnoreCase))
                        return i;
                }
            }
            return ProtocolTableCodec.ParseChecksumModeIndex(text);
        }

        private void LoadProtocolRulesIntoGrid(List<ProtocolRuleConfig> rules)
        {
            loadingProtocolFields = true;
            try
            {
                protocolRules.Clear();
                protocolRulesGrid.Rows.Clear();
                protocolFieldsGrid.Rows.Clear();
                selectedProtocolRuleIndex = -1;

                var source = (rules == null || rules.Count == 0)
                    ? new List<ProtocolRuleConfig> { ProtocolRuleConfig.CreateSampleRule() }
                    : rules;

                foreach (var rule in CloneProtocolRules(source))
                {
                    protocolRules.Add(rule);
                    protocolRulesGrid.Rows.Add(
                        rule.Enabled,
                        rule.Name,
                        ProtocolRuleConfig.NormalizeDirection(rule.Direction),
                        rule.MatchPattern,
                        rule.FixedLength.ToString(),
                        GetProtocolChecksumShortName(rule.ChecksumModeIndex));
                }

                if (protocolRulesGrid.Rows.Count > 0)
                {
                    selectedProtocolRuleIndex = 0;
                    protocolRulesGrid.ClearSelection();
                    protocolRulesGrid.Rows[0].Selected = true;
                    LoadProtocolFieldsAndOptions(protocolRules[0]);
                }
                else
                {
                    LoadProtocolFieldsAndOptions(null);
                }

                RecompileProtocolParser();
            }
            finally
            {
                loadingProtocolFields = false;
            }
        }

        private void LoadProtocolFieldsAndOptions(ProtocolRuleConfig rule)
        {
            var wasLoading = loadingProtocolFields;
            loadingProtocolFields = true;
            try
            {
                protocolFieldsGrid.Rows.Clear();
                if (rule == null)
                {
                    protocolLenOffInput.Value = -1;
                    protocolLenExtraInput.Value = 0;
                    protocolCrcStartInput.Value = 0;
                    protocolTailInput.Text = string.Empty;
                    return;
                }

                protocolLenOffInput.Value = ClampDecimal(rule.LengthByteOffset, protocolLenOffInput.Minimum, protocolLenOffInput.Maximum);
                protocolLenExtraInput.Value = ClampDecimal(rule.LengthExtraBytes, protocolLenExtraInput.Minimum, protocolLenExtraInput.Maximum);
                protocolCrcStartInput.Value = ClampDecimal(rule.ChecksumStartOffset, protocolCrcStartInput.Minimum, protocolCrcStartInput.Maximum);
                protocolTailInput.Text = rule.TailHex ?? string.Empty;

                if (rule.Fields != null)
                {
                    for (var i = 0; i < rule.Fields.Count; i++)
                    {
                        var f = rule.Fields[i];
                        var dataType = ProtocolDataTypeNames.Contains(f.DataType) ? f.DataType : "uint8";
                        var endian = string.Equals(f.Endian, "LE", StringComparison.OrdinalIgnoreCase) ? "LE" : "BE";
                        protocolFieldsGrid.Rows.Add(
                            f.Name ?? string.Empty,
                            f.ByteOffset.ToString(),
                            f.ByteLength.ToString(),
                            dataType,
                            endian,
                            f.BitRange ?? string.Empty,
                            f.Scale.ToString(System.Globalization.CultureInfo.InvariantCulture),
                            f.Offset.ToString(System.Globalization.CultureInfo.InvariantCulture),
                            f.Unit ?? string.Empty,
                            f.EnumMap ?? string.Empty);
                    }
                }
            }
            finally
            {
                loadingProtocolFields = wasLoading;
            }
        }

        private void SaveSelectedProtocolFieldsQuietly()
        {
            if (loadingProtocolFields || selectedProtocolRuleIndex < 0 || selectedProtocolRuleIndex >= protocolRules.Count)
                return;

            protocolRulesGrid.EndEdit();
            protocolFieldsGrid.EndEdit();
            SyncProtocolRuleRowsToModel();

            var rule = protocolRules[selectedProtocolRuleIndex];
            rule.LengthByteOffset = (int)protocolLenOffInput.Value;
            rule.LengthExtraBytes = (int)protocolLenExtraInput.Value;
            rule.ChecksumStartOffset = (int)protocolCrcStartInput.Value;
            rule.TailHex = (protocolTailInput.Text ?? string.Empty).Trim();

            var fields = new List<ProtocolFieldConfig>();
            foreach (DataGridViewRow row in protocolFieldsGrid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var name = Convert.ToString(row.Cells[0].Value) ?? string.Empty;
                var offsetText = Convert.ToString(row.Cells[1].Value);
                if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(offsetText))
                    continue;

                int byteOffset;
                if (!int.TryParse(offsetText, out byteOffset) || byteOffset < 0)
                    byteOffset = 0;

                int byteLen;
                if (!int.TryParse(Convert.ToString(row.Cells[2].Value), out byteLen))
                    byteLen = 1;

                var dataType = Convert.ToString(row.Cells[3].Value) ?? "uint8";
                if (!ProtocolDataTypeNames.Contains(dataType))
                    dataType = "uint8";

                var endian = string.Equals(Convert.ToString(row.Cells[4].Value), "LE", StringComparison.OrdinalIgnoreCase) ? "LE" : "BE";

                double scale;
                if (!double.TryParse(Convert.ToString(row.Cells[6].Value), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out scale))
                    scale = 1.0;

                double valOffset;
                if (!double.TryParse(Convert.ToString(row.Cells[7].Value), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out valOffset))
                    valOffset = 0.0;

                fields.Add(new ProtocolFieldConfig
                {
                    Name = name.Trim(),
                    ByteOffset = byteOffset,
                    ByteLength = byteLen,
                    DataType = dataType,
                    Endian = endian,
                    BitRange = (Convert.ToString(row.Cells[5].Value) ?? string.Empty).Trim(),
                    Scale = scale,
                    Offset = valOffset,
                    Unit = (Convert.ToString(row.Cells[8].Value) ?? string.Empty).Trim(),
                    EnumMap = (Convert.ToString(row.Cells[9].Value) ?? string.Empty).Trim()
                });
            }

            rule.Fields = fields;
        }

        private void SyncProtocolRuleRowsToModel()
        {
            var count = Math.Min(protocolRules.Count, protocolRulesGrid.Rows.Count);
            for (var i = 0; i < count; i++)
            {
                var row = protocolRulesGrid.Rows[i];
                var r = protocolRules[i];
                r.Enabled = Convert.ToBoolean(row.Cells[0].Value ?? false);
                r.Name = (Convert.ToString(row.Cells[1].Value) ?? string.Empty).Trim();
                r.Direction = ProtocolRuleConfig.NormalizeDirection(Convert.ToString(row.Cells[2].Value));
                r.MatchPattern = (Convert.ToString(row.Cells[3].Value) ?? string.Empty).Trim();

                int fixedLen;
                if (!int.TryParse(Convert.ToString(row.Cells[4].Value), out fixedLen) || fixedLen < 0)
                    fixedLen = 0;
                r.FixedLength = fixedLen;
                r.ChecksumModeIndex = ParseProtocolChecksumShortName(Convert.ToString(row.Cells[5].Value));
            }
        }

        private void RecompileProtocolParser()
        {
            protocolParser.SetRules(protocolRules);
        }

        private void HandleProtocolParseResults(List<ProtocolParseResult> results, bool allowInline)
        {
            if (results == null || results.Count == 0)
                return;

            var mode = (ProtocolDisplayMode)Math.Max(0, protocolDisplayModeSelector.SelectedIndex);
            var showInline = allowInline && (mode == ProtocolDisplayMode.InlineAndPanel || mode == ProtocolDisplayMode.InlineOnly);
            var showPanel = (mode == ProtocolDisplayMode.InlineAndPanel || mode == ProtocolDisplayMode.PanelOnly);

            if (showInline)
            {
                for (var i = 0; i < results.Count; i++)
                {
                    var res = results[i];
                    if (!atLineStart)
                        AppendColoredText(Environment.NewLine, LogMetaColor);
                    var color = res.ChecksumStatus == ProtocolChecksumStatus.Invalid ? LogTranslateWarnColor : LogTranslateOkColor;
                    AppendColoredText(res.InlineLine + Environment.NewLine, color);
                    atLineStart = true;
                }
                TrimReceiveBoxIfNeeded();
                ScrollReceiveToEnd();
            }

            if (showPanel)
            {
                var followLatest = protocolLogGrid.Rows.Count == 0
                                   || (protocolLogGrid.SelectedRows.Count > 0
                                       && protocolLogGrid.SelectedRows[0].Index == protocolLogGrid.Rows.Count - 1);

                for (var i = 0; i < results.Count; i++)
                {
                    var res = results[i];
                    protocolLogEntries.Add(res);
                    var crcText = res.ChecksumStatus == ProtocolChecksumStatus.Valid
                        ? "OK"
                        : (res.ChecksumStatus == ProtocolChecksumStatus.Invalid ? "ERR" : "-");
                    var rowIndex = protocolLogGrid.Rows.Add(
                        res.Timestamp.ToString("HH:mm:ss.fff"),
                        res.Direction,
                        res.RuleName,
                        crcText,
                        res.Summary);

                    if (res.ChecksumStatus == ProtocolChecksumStatus.Valid)
                        protocolLogGrid.Rows[rowIndex].Cells[3].Style.ForeColor = StatusOkColor;
                    else if (res.ChecksumStatus == ProtocolChecksumStatus.Invalid)
                        protocolLogGrid.Rows[rowIndex].Cells[3].Style.ForeColor = StatusErrorColor;
                }

                while (protocolLogEntries.Count > MaxProtocolLogRows && protocolLogGrid.Rows.Count > 0)
                {
                    protocolLogEntries.RemoveAt(0);
                    protocolLogGrid.Rows.RemoveAt(0);
                }

                protocolLogCountLabel.Text = "已解析 " + protocolLogEntries.Count + " 帧";

                if (followLatest && protocolLogGrid.Rows.Count > 0)
                {
                    var last = protocolLogGrid.Rows.Count - 1;
                    protocolLogGrid.ClearSelection();
                    protocolLogGrid.Rows[last].Selected = true;
                    protocolLogGrid.FirstDisplayedScrollingRowIndex = last;
                    protocolLogDetailBox.Text = protocolLogEntries[last].DetailText;
                }
            }
        }

        private void ProtocolEnableToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (applyingConfig)
                return;

            SaveSelectedProtocolFieldsQuietly();
            RecompileProtocolParser();
            protocolParser.Reset();

            if (protocolEnableToggle.Checked)
                SetStatus("协议自动翻译已启用（" + protocolParser.ActiveRuleCount + " 条有效规则）", StatusOkColor);
            else
                SetStatus("协议自动翻译已关闭", MutedColor);
        }

        private void ProtocolRulesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingProtocolFields || protocolRulesGrid.SelectedRows.Count == 0)
                return;

            var nextIndex = protocolRulesGrid.SelectedRows[0].Index;
            if (nextIndex == selectedProtocolRuleIndex || nextIndex < 0 || nextIndex >= protocolRules.Count)
                return;

            SaveSelectedProtocolFieldsQuietly();
            selectedProtocolRuleIndex = nextIndex;
            LoadProtocolFieldsAndOptions(protocolRules[nextIndex]);
            RecompileProtocolParser();
        }

        private void ProtocolRulesGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loadingProtocolFields || e.RowIndex < 0 || e.RowIndex >= protocolRules.Count)
                return;

            SyncProtocolRuleRowsToModel();
            RecompileProtocolParser();
        }

        private void ProtocolRulesGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (protocolRulesGrid.IsCurrentCellDirty)
                protocolRulesGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void ProtocolFieldsGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loadingProtocolFields || selectedProtocolRuleIndex < 0)
                return;

            SaveSelectedProtocolFieldsQuietly();
            RecompileProtocolParser();
        }

        private void ProtocolFieldsGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (protocolFieldsGrid.IsCurrentCellDirty)
                protocolFieldsGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void ProtocolFrameOptions_Changed(object sender, EventArgs e)
        {
            if (loadingProtocolFields || selectedProtocolRuleIndex < 0 || selectedProtocolRuleIndex >= protocolRules.Count)
                return;

            var rule = protocolRules[selectedProtocolRuleIndex];
            rule.LengthByteOffset = (int)protocolLenOffInput.Value;
            rule.LengthExtraBytes = (int)protocolLenExtraInput.Value;
            rule.ChecksumStartOffset = (int)protocolCrcStartInput.Value;
            rule.TailHex = (protocolTailInput.Text ?? string.Empty).Trim();
            RecompileProtocolParser();
        }

        private void ProtocolGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void AddProtocolRuleButton_Click(object sender, EventArgs e)
        {
            SaveSelectedProtocolFieldsQuietly();
            var newRule = new ProtocolRuleConfig
            {
                Name = "协议 " + (protocolRules.Count + 1),
                Enabled = true,
                Direction = "ALL",
                MatchPattern = "AA 55",
                FixedLength = 0,
                LengthByteOffset = -1,
                ChecksumModeIndex = 0
            };
            protocolRules.Add(newRule);

            loadingProtocolFields = true;
            var index = protocolRulesGrid.Rows.Add(
                newRule.Enabled,
                newRule.Name,
                newRule.Direction,
                newRule.MatchPattern,
                newRule.FixedLength.ToString(),
                GetProtocolChecksumShortName(newRule.ChecksumModeIndex));
            selectedProtocolRuleIndex = index;
            protocolRulesGrid.ClearSelection();
            protocolRulesGrid.Rows[index].Selected = true;
            LoadProtocolFieldsAndOptions(newRule);
            loadingProtocolFields = false;
            RecompileProtocolParser();
        }

        private void RemoveProtocolRuleButton_Click(object sender, EventArgs e)
        {
            if (protocolRulesGrid.SelectedRows.Count == 0)
                return;

            var index = protocolRulesGrid.SelectedRows[0].Index;
            if (index < 0 || index >= protocolRules.Count)
                return;

            loadingProtocolFields = true;
            protocolRules.RemoveAt(index);
            protocolRulesGrid.Rows.RemoveAt(index);
            if (protocolRulesGrid.Rows.Count > 0)
            {
                var next = Math.Min(index, protocolRulesGrid.Rows.Count - 1);
                selectedProtocolRuleIndex = next;
                protocolRulesGrid.ClearSelection();
                protocolRulesGrid.Rows[next].Selected = true;
                LoadProtocolFieldsAndOptions(protocolRules[next]);
            }
            else
            {
                selectedProtocolRuleIndex = -1;
                LoadProtocolFieldsAndOptions(null);
            }
            loadingProtocolFields = false;
            RecompileProtocolParser();
        }

        private void AddProtocolFieldButton_Click(object sender, EventArgs e)
        {
            if (selectedProtocolRuleIndex < 0 || selectedProtocolRuleIndex >= protocolRules.Count)
                return;

            var index = protocolFieldsGrid.Rows.Add("字段" + (protocolFieldsGrid.Rows.Count + 1), "0", "1", "uint8", "BE", "", "1", "0", "", "");
            protocolFieldsGrid.ClearSelection();
            protocolFieldsGrid.Rows[index].Selected = true;
            protocolFieldsGrid.CurrentCell = protocolFieldsGrid.Rows[index].Cells[0];
            SaveSelectedProtocolFieldsQuietly();
            RecompileProtocolParser();
        }

        private void RemoveProtocolFieldButton_Click(object sender, EventArgs e)
        {
            if (protocolFieldsGrid.SelectedRows.Count == 0)
                return;

            var row = protocolFieldsGrid.SelectedRows[0];
            if (!row.IsNewRow)
                protocolFieldsGrid.Rows.Remove(row);
            SaveSelectedProtocolFieldsQuietly();
            RecompileProtocolParser();
        }

        private void MoveUpProtocolFieldButton_Click(object sender, EventArgs e)
        {
            MoveProtocolFieldRow(-1);
        }

        private void MoveDownProtocolFieldButton_Click(object sender, EventArgs e)
        {
            MoveProtocolFieldRow(1);
        }

        private void MoveProtocolFieldRow(int delta)
        {
            if (protocolFieldsGrid.SelectedRows.Count == 0)
                return;

            protocolFieldsGrid.EndEdit();
            var index = protocolFieldsGrid.SelectedRows[0].Index;
            var target = index + delta;
            if (target < 0 || target >= protocolFieldsGrid.Rows.Count)
                return;

            var row = protocolFieldsGrid.Rows[index];
            var values = new object[row.Cells.Count];
            for (var c = 0; c < row.Cells.Count; c++)
                values[c] = row.Cells[c].Value;

            loadingProtocolFields = true;
            protocolFieldsGrid.Rows.RemoveAt(index);
            protocolFieldsGrid.Rows.Insert(target, values);
            protocolFieldsGrid.ClearSelection();
            protocolFieldsGrid.Rows[target].Selected = true;
            loadingProtocolFields = false;

            SaveSelectedProtocolFieldsQuietly();
            RecompileProtocolParser();
        }

        private void ProtocolImportButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "导入协议表";
                dialog.Filter = "协议表 (*.xlsx;*.csv;*.json)|*.xlsx;*.csv;*.json|Excel 工作簿 (*.xlsx)|*.xlsx|CSV 文件 (*.csv)|*.csv|JSON 文件 (*.json)|*.json";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var imported = ProtocolTableCodec.ImportFile(dialog.FileName);
                    if (imported.Count == 0)
                    {
                        MessageBox.Show(this, "协议表中没有解析到有效规则，请检查表头或先下载模板。", "导入提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    LoadProtocolRulesIntoGrid(imported);
                    SaveConfigFromUi();
                    SetStatus("已导入 " + imported.Count + " 条协议规则（" + Path.GetFileName(dialog.FileName) + "）", StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("导入协议表失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "导入协议表失败：" + ex.Message, "导入失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ProtocolExportButton_Click(object sender, EventArgs e)
        {
            SaveSelectedProtocolFieldsQuietly();
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "导出协议表";
                dialog.Filter = "CSV 表格（Excel 可直接编辑） (*.csv)|*.csv|JSON 文件 (*.json)|*.json";
                dialog.FileName = "ProtocolTable";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    if (dialog.FilterIndex == 2 || dialog.FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                        ProtocolTableCodec.ExportJson(dialog.FileName, protocolRules);
                    else
                        ProtocolTableCodec.ExportCsv(dialog.FileName, protocolRules);

                    SetStatus("已导出 " + protocolRules.Count + " 条协议规则到 " + Path.GetFileName(dialog.FileName), StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("导出协议表失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "导出协议表失败：" + ex.Message, "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportProtocolTemplateButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "下载协议表 CSV 模板";
                dialog.Filter = "CSV 表格 (*.csv)|*.csv";
                dialog.FileName = "协议表模板.csv";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ProtocolTableCodec.ExportSampleTemplateCsv(dialog.FileName);
                    SetStatus("已生成协议表模板：" + Path.GetFileName(dialog.FileName) + "（可用 Excel 编辑后导入）", StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("生成模板失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "生成模板失败：" + ex.Message, "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AiImportProtocolButton_Click(object sender, EventArgs e)
        {
            SaveSelectedProtocolFieldsQuietly();

            using (var dialog = new AiProtocolImportForm(appConfig))
            {
                var result = dialog.ShowDialog(this);

                if (appConfig == null)
                    appConfig = AppConfig.CreateDefault();

                appConfig.AiProviderPreset = dialog.SelectedPreset;
                appConfig.AiBaseUrl = dialog.ApiBaseUrl;
                appConfig.AiModel = dialog.ApiModel;
                appConfig.AiApiKeyProtected = dialog.ProtectedApiKey;

                if (result == DialogResult.OK && dialog.ParsedRules.Count > 0)
                {
                    var updated = dialog.ReplaceExisting
                        ? new List<ProtocolRuleConfig>()
                        : CloneProtocolRules(protocolRules);

                    for (var i = 0; i < dialog.ParsedRules.Count; i++)
                        updated.Add(dialog.ParsedRules[i].Clone());

                    LoadProtocolRulesIntoGrid(updated);
                    if (!protocolEnableToggle.Checked)
                        protocolEnableToggle.Checked = true;

                    SaveConfigFromUi();
                    var modeText = dialog.ReplaceExisting ? "替换" : "追加";
                    SetStatus("AI 已" + modeText + "导入 " + dialog.ParsedRules.Count + " 条协议规则", StatusOkColor);
                }
                else
                {
                    try
                    {
                        SaveConfigFromUi();
                    }
                    catch
                    {
                    }
                }
            }
        }

        private void ClearProtocolLogButton_Click(object sender, EventArgs e)
        {
            protocolLogEntries.Clear();
            protocolLogGrid.Rows.Clear();
            protocolLogDetailBox.Clear();
            protocolLogCountLabel.Text = "已解析 0 帧";
            protocolParser.Reset();
            SetStatus("协议译文记录已清空", StatusOkColor);
        }

        private void ExportProtocolLogButton_Click(object sender, EventArgs e)
        {
            if (protocolLogEntries.Count == 0)
            {
                SetStatus("当前无协议译文可导出", StatusWarnColor);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "导出协议译文日志";
                dialog.Filter = "CSV 文件 (*.csv)|*.csv";
                dialog.FileName = "ProtocolLog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("时间,方向,协议名,校验,原始HEX,翻译结果");
                    for (var i = 0; i < protocolLogEntries.Count; i++)
                    {
                        var r = protocolLogEntries[i];
                        var crc = r.ChecksumStatus == ProtocolChecksumStatus.Valid
                            ? "OK"
                            : (r.ChecksumStatus == ProtocolChecksumStatus.Invalid ? "ERR" : "-");
                        sb.Append(r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(',')
                          .Append(CsvEscape(r.Direction)).Append(',')
                          .Append(CsvEscape(r.RuleName)).Append(',')
                          .Append(crc).Append(',')
                          .Append(CsvEscape(r.RawHex)).Append(',')
                          .Append(CsvEscape(r.Summary)).Append("\r\n");
                    }
                    File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
                    SetStatus("已导出 " + protocolLogEntries.Count + " 条译文到 " + Path.GetFileName(dialog.FileName), StatusOkColor);
                }
                catch (Exception ex)
                {
                    SetStatus("导出译文失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "导出译文失败：" + ex.Message, "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvEscape(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            if (value.IndexOfAny(new char[] { ',', '"', '\r', '\n' }) >= 0)
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        private void ProtocolLogGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (protocolLogGrid.SelectedRows.Count == 0)
                return;

            var index = protocolLogGrid.SelectedRows[0].Index;
            if (index >= 0 && index < protocolLogEntries.Count)
                protocolLogDetailBox.Text = protocolLogEntries[index].DetailText;
        }

        #endregion
    }
}
