namespace SComAssistant
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerAccentBar = new SComAssistant.Controls.CardPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.moreToolsButton = new SComAssistant.Controls.RoundedButton();
            this.workspaceSplit = new System.Windows.Forms.SplitContainer();
            this.connectionPanel = new SComAssistant.Controls.CardPanel();
            this.connectionFieldsScroll = new System.Windows.Forms.Panel();
            this.connectionFieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.portLabel = new System.Windows.Forms.Label();
            this.portRowLayout = new System.Windows.Forms.TableLayoutPanel();
            this.portSelector = new System.Windows.Forms.ComboBox();
            this.refreshPortsButton = new SComAssistant.Controls.RoundedButton();
            this.baudParityRowLayout = new System.Windows.Forms.TableLayoutPanel();
            this.baudLabel = new System.Windows.Forms.Label();
            this.parityLabel = new System.Windows.Forms.Label();
            this.baudSelector = new System.Windows.Forms.ComboBox();
            this.paritySelector = new System.Windows.Forms.ComboBox();
            this.bitsRowLayout = new System.Windows.Forms.TableLayoutPanel();
            this.dataBitsLabel = new System.Windows.Forms.Label();
            this.stopBitsLabel = new System.Windows.Forms.Label();
            this.dataBitsSelector = new System.Windows.Forms.ComboBox();
            this.stopBitsSelector = new System.Windows.Forms.ComboBox();
            this.flowLabel = new System.Windows.Forms.Label();
            this.flowRowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.noFlowToggle = new System.Windows.Forms.RadioButton();
            this.rtsFlowToggle = new System.Windows.Forms.RadioButton();
            this.linesLabel = new System.Windows.Forms.Label();
            this.linesRowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.dtrToggle = new System.Windows.Forms.CheckBox();
            this.rtsLineToggle = new System.Windows.Forms.CheckBox();
            this.connectionFooterPanel = new System.Windows.Forms.Panel();
            this.connectButton = new SComAssistant.Controls.RoundedButton();
            this.connectionStatusBadge = new SComAssistant.Controls.CardPanel();
            this.connectionStatus = new System.Windows.Forms.Label();
            this.connectionHeaderPanel = new System.Windows.Forms.Panel();
            this.connectionTitleLabel = new System.Windows.Forms.Label();
            this.defaultConfigButton = new SComAssistant.Controls.RoundedButton();
            this.connectionSubtitleLabel = new System.Windows.Forms.Label();
            this.connectionHeaderDivider = new System.Windows.Forms.Panel();
            this.utilitySplit = new System.Windows.Forms.SplitContainer();
            this.consoleLayout = new System.Windows.Forms.TableLayoutPanel();
            this.receivePanel = new SComAssistant.Controls.CardPanel();
            this.receiveBodyOuter = new System.Windows.Forms.Panel();
            this.receiveBoxHost = new SComAssistant.Controls.CardPanel();
            this.receiveBox = new System.Windows.Forms.RichTextBox();
            this.receiveContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectAllMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receiveHeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.receiveTitleBar = new System.Windows.Forms.Panel();
            this.receiveTitleLabel = new System.Windows.Forms.Label();
            this.receiveActionsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.clearReceiveButton = new SComAssistant.Controls.RoundedButton();
            this.saveLogButton = new SComAssistant.Controls.RoundedButton();
            this.pauseDisplayButton = new SComAssistant.Controls.RoundedButton();
            this.receiveDivider1 = new System.Windows.Forms.Panel();
            this.receiveToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.hexReceiveToggle = new System.Windows.Forms.CheckBox();
            this.timestampToggle = new System.Windows.Forms.CheckBox();
            this.showTxEchoToggle = new System.Windows.Forms.CheckBox();
            this.wordWrapToggle = new System.Windows.Forms.CheckBox();
            this.encodingLabel = new System.Windows.Forms.Label();
            this.encodingSelector = new System.Windows.Forms.ComboBox();
            this.receiveDivider2 = new System.Windows.Forms.Panel();
            this.sendPanel = new SComAssistant.Controls.CardPanel();
            this.sendBodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.sendBoxHost = new SComAssistant.Controls.CardPanel();
            this.sendBox = new System.Windows.Forms.TextBox();
            this.sendButton = new SComAssistant.Controls.RoundedButton();
            this.sendHeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.sendTitleBar = new System.Windows.Forms.Panel();
            this.sendTitleLabel = new System.Windows.Forms.Label();
            this.historyFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.checksumLabel = new System.Windows.Forms.Label();
            this.checksumModeSelector = new System.Windows.Forms.ComboBox();
            this.historyLabel = new System.Windows.Forms.Label();
            this.sendHistorySelector = new System.Windows.Forms.ComboBox();
            this.sendDivider1 = new System.Windows.Forms.Panel();
            this.sendToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.hexSendToggle = new System.Windows.Forms.CheckBox();
            this.lineEndingLabel = new System.Windows.Forms.Label();
            this.lineEndingSelector = new System.Windows.Forms.ComboBox();
            this.timerSendToggle = new System.Windows.Forms.CheckBox();
            this.timerIntervalInput = new System.Windows.Forms.NumericUpDown();
            this.timerUnitLabel = new System.Windows.Forms.Label();
            this.sendDivider2 = new System.Windows.Forms.Panel();
            this.toolsPanel = new SComAssistant.Controls.CardPanel();
            this.toolsTabControl = new System.Windows.Forms.TabControl();
            this.quickSendTabPage = new System.Windows.Forms.TabPage();
            this.quickSendLayout = new System.Windows.Forms.TableLayoutPanel();
            this.quickTopBar = new System.Windows.Forms.FlowLayoutPanel();
            this.addQuickCmdButton = new SComAssistant.Controls.RoundedButton();
            this.removeQuickCmdButton = new SComAssistant.Controls.RoundedButton();
            this.moveUpQuickCmdButton = new SComAssistant.Controls.RoundedButton();
            this.moveDownQuickCmdButton = new SComAssistant.Controls.RoundedButton();
            this.quickGridHost = new SComAssistant.Controls.CardPanel();
            this.quickCommandsGrid = new System.Windows.Forms.DataGridView();
            this.quickEnabledColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.quickNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quickHexColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.quickPayloadColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quickSendActionColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.quickBottomBar = new System.Windows.Forms.FlowLayoutPanel();
            this.batchIntervalLabel = new System.Windows.Forms.Label();
            this.batchIntervalInput = new System.Windows.Forms.NumericUpDown();
            this.batchUnitLabel = new System.Windows.Forms.Label();
            this.batchSendButton = new SComAssistant.Controls.RoundedButton();
            this.autoReplyTabPage = new System.Windows.Forms.TabPage();
            this.autoReplyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.autoReplyTopBar = new System.Windows.Forms.Panel();
            this.autoReplyToggle = new System.Windows.Forms.CheckBox();
            this.importExportFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.exportTemplatesButton = new SComAssistant.Controls.RoundedButton();
            this.importTemplatesButton = new SComAssistant.Controls.RoundedButton();
            this.autoReplyTriggerLabel = new System.Windows.Forms.Label();
            this.templatesGridHost = new SComAssistant.Controls.CardPanel();
            this.templatesGrid = new System.Windows.Forms.DataGridView();
            this.templateEnabledColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.templateNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.templateAsciiColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.templateTriggerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.templateHitCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.templateButtonsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.addTemplateButton = new SComAssistant.Controls.RoundedButton();
            this.removeTemplateButton = new SComAssistant.Controls.RoundedButton();
            this.autoReplyHintLabel = new System.Windows.Forms.Label();
            this.replyFramesGridHost = new SComAssistant.Controls.CardPanel();
            this.replyFramesGrid = new System.Windows.Forms.DataGridView();
            this.replyDelayColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.replyDataColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.frameButtonsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.addReplyFrameButton = new SComAssistant.Controls.RoundedButton();
            this.removeReplyFrameButton = new SComAssistant.Controls.RoundedButton();
            this.checksumTabPage = new System.Windows.Forms.TabPage();
            this.checksumLayout = new System.Windows.Forms.TableLayoutPanel();
            this.checksumTopBar = new System.Windows.Forms.Panel();
            this.checksumInputLabel = new System.Windows.Forms.Label();
            this.checksumActionsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.clearChecksumButton = new SComAssistant.Controls.RoundedButton();
            this.syncFromSendButton = new SComAssistant.Controls.RoundedButton();
            this.checksumInputHost = new SComAssistant.Controls.CardPanel();
            this.checksumInputBox = new System.Windows.Forms.TextBox();
            this.checksumStatusLabel = new System.Windows.Forms.Label();
            this.checksumGridHost = new SComAssistant.Controls.CardPanel();
            this.checksumResultsGrid = new System.Windows.Forms.DataGridView();
            this.checksumAlgoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.checksumHexColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.checksumApplyColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.plotterTabPage = new System.Windows.Forms.TabPage();
            this.plotterLayout = new System.Windows.Forms.TableLayoutPanel();
            this.plotterTopBar = new System.Windows.Forms.FlowLayoutPanel();
            this.plotEnableToggle = new System.Windows.Forms.CheckBox();
            this.plotPauseButton = new SComAssistant.Controls.RoundedButton();
            this.plotClearButton = new SComAssistant.Controls.RoundedButton();
            this.waveformPlotHost = new SComAssistant.Controls.CardPanel();
            this.waveformPlot = new SComAssistant.Controls.WaveformPlotControl();
            this.plotterBottomBar = new System.Windows.Forms.FlowLayoutPanel();
            this.plotPointsLabel = new System.Windows.Forms.Label();
            this.plotPointsSelector = new System.Windows.Forms.ComboBox();
            this.exportPlotCsvButton = new SComAssistant.Controls.RoundedButton();
            this.protocolTabPage = new System.Windows.Forms.TabPage();
            this.protocolLayout = new System.Windows.Forms.TableLayoutPanel();
            this.protocolTopBar = new System.Windows.Forms.FlowLayoutPanel();
            this.protocolEnableToggle = new System.Windows.Forms.CheckBox();
            this.protocolDisplayModeLabel = new System.Windows.Forms.Label();
            this.protocolDisplayModeSelector = new System.Windows.Forms.ComboBox();
            this.protocolImportButton = new SComAssistant.Controls.RoundedButton();
            this.protocolExportButton = new SComAssistant.Controls.RoundedButton();
            this.protocolInnerTabs = new System.Windows.Forms.TabControl();
            this.protocolConfigSubTab = new System.Windows.Forms.TabPage();
            this.protocolConfigLayout = new System.Windows.Forms.TableLayoutPanel();
            this.protocolRulesHeaderLabel = new System.Windows.Forms.Label();
            this.protocolRulesGridHost = new SComAssistant.Controls.CardPanel();
            this.protocolRulesGrid = new System.Windows.Forms.DataGridView();
            this.protocolRuleEnabledColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.protocolRuleNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolRuleDirColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.protocolRulePatternColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolRuleLenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolRuleChecksumColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.protocolFrameOptionsBar = new System.Windows.Forms.FlowLayoutPanel();
            this.protocolLenOffLabel = new System.Windows.Forms.Label();
            this.protocolLenOffInput = new System.Windows.Forms.NumericUpDown();
            this.protocolLenExtraLabel = new System.Windows.Forms.Label();
            this.protocolLenExtraInput = new System.Windows.Forms.NumericUpDown();
            this.protocolCrcStartLabel = new System.Windows.Forms.Label();
            this.protocolCrcStartInput = new System.Windows.Forms.NumericUpDown();
            this.protocolTailLabel = new System.Windows.Forms.Label();
            this.protocolTailInput = new System.Windows.Forms.TextBox();
            this.protocolRuleButtonsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.addProtocolRuleButton = new SComAssistant.Controls.RoundedButton();
            this.removeProtocolRuleButton = new SComAssistant.Controls.RoundedButton();
            this.exportProtocolTemplateButton = new SComAssistant.Controls.RoundedButton();
            this.aiImportProtocolButton = new SComAssistant.Controls.RoundedButton();
            this.protocolFieldsHeaderLabel = new System.Windows.Forms.Label();
            this.protocolFieldsGridHost = new SComAssistant.Controls.CardPanel();
            this.protocolFieldsGrid = new System.Windows.Forms.DataGridView();
            this.protocolFieldNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldOffsetColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldLenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldTypeColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.protocolFieldEndianColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.protocolFieldBitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldScaleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldValOffsetColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldUnitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldEnumColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolFieldButtonsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.addProtocolFieldButton = new SComAssistant.Controls.RoundedButton();
            this.removeProtocolFieldButton = new SComAssistant.Controls.RoundedButton();
            this.moveUpProtocolFieldButton = new SComAssistant.Controls.RoundedButton();
            this.moveDownProtocolFieldButton = new SComAssistant.Controls.RoundedButton();
            this.protocolLogSubTab = new System.Windows.Forms.TabPage();
            this.protocolLogLayout = new System.Windows.Forms.TableLayoutPanel();
            this.protocolLogTopBar = new System.Windows.Forms.FlowLayoutPanel();
            this.clearProtocolLogButton = new SComAssistant.Controls.RoundedButton();
            this.exportProtocolLogButton = new SComAssistant.Controls.RoundedButton();
            this.protocolLogCountLabel = new System.Windows.Forms.Label();
            this.protocolLogGridHost = new SComAssistant.Controls.CardPanel();
            this.protocolLogGrid = new System.Windows.Forms.DataGridView();
            this.protocolLogTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolLogDirColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolLogRuleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolLogCrcColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolLogSummaryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.protocolLogDetailHost = new SComAssistant.Controls.CardPanel();
            this.protocolLogDetailBox = new System.Windows.Forms.TextBox();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.readyLabel = new System.Windows.Forms.Label();
            this.statusRightFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.resetCountersButton = new SComAssistant.Controls.RoundedButton();
            this.byteCountLabel = new System.Windows.Forms.Label();
            this.uiFlushTimer = new System.Windows.Forms.Timer(this.components);
            this.periodicSendTimer = new System.Windows.Forms.Timer(this.components);
            this.portDebounceTimer = new System.Windows.Forms.Timer(this.components);
            this.mainLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.workspaceSplit)).BeginInit();
            this.workspaceSplit.Panel1.SuspendLayout();
            this.workspaceSplit.Panel2.SuspendLayout();
            this.workspaceSplit.SuspendLayout();
            this.connectionPanel.SuspendLayout();
            this.connectionFieldsScroll.SuspendLayout();
            this.connectionFieldsLayout.SuspendLayout();
            this.portRowLayout.SuspendLayout();
            this.baudParityRowLayout.SuspendLayout();
            this.bitsRowLayout.SuspendLayout();
            this.flowRowPanel.SuspendLayout();
            this.linesRowPanel.SuspendLayout();
            this.connectionFooterPanel.SuspendLayout();
            this.connectionStatusBadge.SuspendLayout();
            this.connectionHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.utilitySplit)).BeginInit();
            this.utilitySplit.Panel1.SuspendLayout();
            this.utilitySplit.Panel2.SuspendLayout();
            this.utilitySplit.SuspendLayout();
            this.consoleLayout.SuspendLayout();
            this.receivePanel.SuspendLayout();
            this.receiveBodyOuter.SuspendLayout();
            this.receiveBoxHost.SuspendLayout();
            this.receiveContextMenu.SuspendLayout();
            this.receiveHeaderLayout.SuspendLayout();
            this.receiveTitleBar.SuspendLayout();
            this.receiveActionsFlow.SuspendLayout();
            this.receiveToolbar.SuspendLayout();
            this.sendPanel.SuspendLayout();
            this.sendBodyLayout.SuspendLayout();
            this.sendBoxHost.SuspendLayout();
            this.sendHeaderLayout.SuspendLayout();
            this.sendTitleBar.SuspendLayout();
            this.historyFlow.SuspendLayout();
            this.sendToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerIntervalInput)).BeginInit();
            this.toolsPanel.SuspendLayout();
            this.toolsTabControl.SuspendLayout();
            this.quickSendTabPage.SuspendLayout();
            this.quickSendLayout.SuspendLayout();
            this.quickTopBar.SuspendLayout();
            this.quickGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.quickCommandsGrid)).BeginInit();
            this.quickBottomBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.batchIntervalInput)).BeginInit();
            this.autoReplyTabPage.SuspendLayout();
            this.autoReplyLayout.SuspendLayout();
            this.autoReplyTopBar.SuspendLayout();
            this.importExportFlow.SuspendLayout();
            this.templatesGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.templatesGrid)).BeginInit();
            this.templateButtonsFlow.SuspendLayout();
            this.replyFramesGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.replyFramesGrid)).BeginInit();
            this.frameButtonsFlow.SuspendLayout();
            this.checksumTabPage.SuspendLayout();
            this.checksumLayout.SuspendLayout();
            this.checksumTopBar.SuspendLayout();
            this.checksumActionsFlow.SuspendLayout();
            this.checksumInputHost.SuspendLayout();
            this.checksumGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checksumResultsGrid)).BeginInit();
            this.plotterTabPage.SuspendLayout();
            this.plotterLayout.SuspendLayout();
            this.plotterTopBar.SuspendLayout();
            this.waveformPlotHost.SuspendLayout();
            this.plotterBottomBar.SuspendLayout();
            this.protocolTabPage.SuspendLayout();
            this.protocolLayout.SuspendLayout();
            this.protocolTopBar.SuspendLayout();
            this.protocolInnerTabs.SuspendLayout();
            this.protocolConfigSubTab.SuspendLayout();
            this.protocolConfigLayout.SuspendLayout();
            this.protocolRulesGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.protocolRulesGrid)).BeginInit();
            this.protocolFrameOptionsBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.protocolLenOffInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.protocolLenExtraInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.protocolCrcStartInput)).BeginInit();
            this.protocolRuleButtonsFlow.SuspendLayout();
            this.protocolFieldsGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.protocolFieldsGrid)).BeginInit();
            this.protocolFieldButtonsFlow.SuspendLayout();
            this.protocolLogSubTab.SuspendLayout();
            this.protocolLogLayout.SuspendLayout();
            this.protocolLogTopBar.SuspendLayout();
            this.protocolLogGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.protocolLogGrid)).BeginInit();
            this.protocolLogDetailHost.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.statusRightFlow.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayout
            // 
            this.mainLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.headerPanel, 0, 0);
            this.mainLayout.Controls.Add(this.workspaceSplit, 0, 1);
            this.mainLayout.Controls.Add(this.statusPanel, 0, 2);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(14, 10, 14, 6);
            this.mainLayout.RowCount = 3;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.mainLayout.Size = new System.Drawing.Size(1260, 780);
            this.mainLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.headerPanel.Controls.Add(this.headerAccentBar);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Controls.Add(this.moreToolsButton);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(14, 10);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1232, 54);
            this.headerPanel.TabIndex = 0;
            // 
            // headerAccentBar
            // 
            this.headerAccentBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.headerAccentBar.BorderColor = System.Drawing.Color.Transparent;
            this.headerAccentBar.BorderThickness = 0F;
            this.headerAccentBar.CornerRadius = 2;
            this.headerAccentBar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.headerAccentBar.Location = new System.Drawing.Point(2, 9);
            this.headerAccentBar.Name = "headerAccentBar";
            this.headerAccentBar.Size = new System.Drawing.Size(4, 36);
            this.headerAccentBar.TabIndex = 3;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 15F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.titleLabel.Location = new System.Drawing.Point(14, 4);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(165, 33);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "串口调试助手";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.subtitleLabel.Location = new System.Drawing.Point(15, 32);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(291, 20);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Serial Port Studio  ·  串口通信与协议调试";
            // 
            // moreToolsButton
            // 
            this.moreToolsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.moreToolsButton.BackColor = System.Drawing.Color.White;
            this.moreToolsButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.moreToolsButton.CornerRadius = 7;
            this.moreToolsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.moreToolsButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.moreToolsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.moreToolsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.moreToolsButton.Location = new System.Drawing.Point(1102, 10);
            this.moreToolsButton.Name = "moreToolsButton";
            this.moreToolsButton.NormalBackColor = System.Drawing.Color.White;
            this.moreToolsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.moreToolsButton.Size = new System.Drawing.Size(128, 34);
            this.moreToolsButton.TabIndex = 2;
            this.moreToolsButton.Text = "收起工具  ◂";
            this.moreToolsButton.Click += new System.EventHandler(this.MoreToolsButton_Click);
            // 
            // workspaceSplit
            // 
            this.workspaceSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.workspaceSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspaceSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.workspaceSplit.Location = new System.Drawing.Point(14, 68);
            this.workspaceSplit.Margin = new System.Windows.Forms.Padding(0);
            this.workspaceSplit.Name = "workspaceSplit";
            // 
            // workspaceSplit.Panel1
            // 
            this.workspaceSplit.Panel1.Controls.Add(this.connectionPanel);
            this.workspaceSplit.Panel1MinSize = 260;
            // 
            // workspaceSplit.Panel2
            // 
            this.workspaceSplit.Panel2.Controls.Add(this.utilitySplit);
            this.workspaceSplit.Panel2MinSize = 600;
            this.workspaceSplit.Size = new System.Drawing.Size(1232, 676);
            this.workspaceSplit.SplitterDistance = 276;
            this.workspaceSplit.SplitterWidth = 10;
            this.workspaceSplit.TabIndex = 1;
            // 
            // connectionPanel
            // 
            this.connectionPanel.BackColor = System.Drawing.Color.White;
            this.connectionPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(238)))));
            this.connectionPanel.Controls.Add(this.connectionFieldsScroll);
            this.connectionPanel.Controls.Add(this.connectionFooterPanel);
            this.connectionPanel.Controls.Add(this.connectionHeaderPanel);
            this.connectionPanel.CornerRadius = 8;
            this.connectionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionPanel.FillColor = System.Drawing.Color.White;
            this.connectionPanel.Location = new System.Drawing.Point(0, 0);
            this.connectionPanel.Name = "connectionPanel";
            this.connectionPanel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.connectionPanel.Size = new System.Drawing.Size(276, 676);
            this.connectionPanel.TabIndex = 0;
            // 
            // connectionFieldsScroll
            // 
            this.connectionFieldsScroll.AutoScroll = true;
            this.connectionFieldsScroll.BackColor = System.Drawing.Color.White;
            this.connectionFieldsScroll.Controls.Add(this.connectionFieldsLayout);
            this.connectionFieldsScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionFieldsScroll.Location = new System.Drawing.Point(4, 61);
            this.connectionFieldsScroll.Name = "connectionFieldsScroll";
            this.connectionFieldsScroll.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.connectionFieldsScroll.Size = new System.Drawing.Size(268, 514);
            this.connectionFieldsScroll.TabIndex = 1;
            // 
            // connectionFieldsLayout
            // 
            this.connectionFieldsLayout.AutoSize = true;
            this.connectionFieldsLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.connectionFieldsLayout.ColumnCount = 1;
            this.connectionFieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.connectionFieldsLayout.Controls.Add(this.portLabel, 0, 0);
            this.connectionFieldsLayout.Controls.Add(this.portRowLayout, 0, 1);
            this.connectionFieldsLayout.Controls.Add(this.baudParityRowLayout, 0, 2);
            this.connectionFieldsLayout.Controls.Add(this.bitsRowLayout, 0, 3);
            this.connectionFieldsLayout.Controls.Add(this.flowLabel, 0, 4);
            this.connectionFieldsLayout.Controls.Add(this.flowRowPanel, 0, 5);
            this.connectionFieldsLayout.Controls.Add(this.linesLabel, 0, 6);
            this.connectionFieldsLayout.Controls.Add(this.linesRowPanel, 0, 7);
            this.connectionFieldsLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.connectionFieldsLayout.Location = new System.Drawing.Point(12, 6);
            this.connectionFieldsLayout.Name = "connectionFieldsLayout";
            this.connectionFieldsLayout.RowCount = 8;
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.connectionFieldsLayout.Size = new System.Drawing.Size(244, 348);
            this.connectionFieldsLayout.TabIndex = 0;
            // 
            // portLabel
            // 
            this.portLabel.AutoSize = true;
            this.portLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.portLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.portLabel.Location = new System.Drawing.Point(0, 8);
            this.portLabel.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
            this.portLabel.Name = "portLabel";
            this.portLabel.Size = new System.Drawing.Size(39, 20);
            this.portLabel.TabIndex = 0;
            this.portLabel.Text = "串口";
            // 
            // portRowLayout
            // 
            this.portRowLayout.AutoSize = true;
            this.portRowLayout.ColumnCount = 2;
            this.portRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.portRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.portRowLayout.Controls.Add(this.portSelector, 0, 0);
            this.portRowLayout.Controls.Add(this.refreshPortsButton, 1, 0);
            this.portRowLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.portRowLayout.Location = new System.Drawing.Point(0, 32);
            this.portRowLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.portRowLayout.Name = "portRowLayout";
            this.portRowLayout.RowCount = 1;
            this.portRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.portRowLayout.Size = new System.Drawing.Size(244, 32);
            this.portRowLayout.TabIndex = 1;
            // 
            // portSelector
            // 
            this.portSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.portSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.portSelector.DropDownWidth = 240;
            this.portSelector.FormattingEnabled = true;
            this.portSelector.Location = new System.Drawing.Point(0, 1);
            this.portSelector.Margin = new System.Windows.Forms.Padding(0, 1, 6, 2);
            this.portSelector.Name = "portSelector";
            this.portSelector.Size = new System.Drawing.Size(180, 28);
            this.portSelector.TabIndex = 0;
            // 
            // refreshPortsButton
            // 
            this.refreshPortsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.refreshPortsButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.refreshPortsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.refreshPortsButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.refreshPortsButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.refreshPortsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.refreshPortsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.refreshPortsButton.Location = new System.Drawing.Point(186, 1);
            this.refreshPortsButton.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.refreshPortsButton.Name = "refreshPortsButton";
            this.refreshPortsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.refreshPortsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.refreshPortsButton.Size = new System.Drawing.Size(58, 28);
            this.refreshPortsButton.TabIndex = 1;
            this.refreshPortsButton.Text = "刷新";
            this.refreshPortsButton.Click += new System.EventHandler(this.RefreshPortsButton_Click);
            // 
            // baudParityRowLayout
            // 
            this.baudParityRowLayout.AutoSize = true;
            this.baudParityRowLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.baudParityRowLayout.ColumnCount = 2;
            this.baudParityRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.baudParityRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.baudParityRowLayout.Controls.Add(this.baudLabel, 0, 0);
            this.baudParityRowLayout.Controls.Add(this.parityLabel, 1, 0);
            this.baudParityRowLayout.Controls.Add(this.baudSelector, 0, 1);
            this.baudParityRowLayout.Controls.Add(this.paritySelector, 1, 1);
            this.baudParityRowLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.baudParityRowLayout.Location = new System.Drawing.Point(0, 78);
            this.baudParityRowLayout.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.baudParityRowLayout.Name = "baudParityRowLayout";
            this.baudParityRowLayout.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.baudParityRowLayout.RowCount = 2;
            this.baudParityRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.baudParityRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.baudParityRowLayout.Size = new System.Drawing.Size(244, 58);
            this.baudParityRowLayout.TabIndex = 2;
            // 
            // baudLabel
            // 
            this.baudLabel.AutoSize = true;
            this.baudLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.baudLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.baudLabel.Location = new System.Drawing.Point(0, 0);
            this.baudLabel.Margin = new System.Windows.Forms.Padding(0, 0, 6, 4);
            this.baudLabel.Name = "baudLabel";
            this.baudLabel.Size = new System.Drawing.Size(54, 20);
            this.baudLabel.TabIndex = 0;
            this.baudLabel.Text = "波特率";
            // 
            // parityLabel
            // 
            this.parityLabel.AutoSize = true;
            this.parityLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.parityLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.parityLabel.Location = new System.Drawing.Point(128, 0);
            this.parityLabel.Margin = new System.Windows.Forms.Padding(6, 0, 0, 4);
            this.parityLabel.Name = "parityLabel";
            this.parityLabel.Size = new System.Drawing.Size(54, 20);
            this.parityLabel.TabIndex = 1;
            this.parityLabel.Text = "校验位";
            // 
            // baudSelector
            // 
            this.baudSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.baudSelector.FormattingEnabled = true;
            this.baudSelector.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200",
            "230400",
            "460800",
            "921600",
            "1000000",
            "1500000",
            "2000000"});
            this.baudSelector.Location = new System.Drawing.Point(0, 25);
            this.baudSelector.Margin = new System.Windows.Forms.Padding(0, 1, 6, 2);
            this.baudSelector.Name = "baudSelector";
            this.baudSelector.Size = new System.Drawing.Size(116, 28);
            this.baudSelector.TabIndex = 2;
            this.baudSelector.Text = "115200";
            // 
            // paritySelector
            // 
            this.paritySelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paritySelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.paritySelector.FormattingEnabled = true;
            this.paritySelector.Items.AddRange(new object[] {
            "无校验",
            "奇校验",
            "偶校验"});
            this.paritySelector.Location = new System.Drawing.Point(128, 25);
            this.paritySelector.Margin = new System.Windows.Forms.Padding(6, 1, 0, 2);
            this.paritySelector.Name = "paritySelector";
            this.paritySelector.Size = new System.Drawing.Size(116, 28);
            this.paritySelector.TabIndex = 3;
            // 
            // bitsRowLayout
            // 
            this.bitsRowLayout.AutoSize = true;
            this.bitsRowLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.bitsRowLayout.ColumnCount = 2;
            this.bitsRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.bitsRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.bitsRowLayout.Controls.Add(this.dataBitsLabel, 0, 0);
            this.bitsRowLayout.Controls.Add(this.stopBitsLabel, 1, 0);
            this.bitsRowLayout.Controls.Add(this.dataBitsSelector, 0, 1);
            this.bitsRowLayout.Controls.Add(this.stopBitsSelector, 1, 1);
            this.bitsRowLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.bitsRowLayout.Location = new System.Drawing.Point(0, 148);
            this.bitsRowLayout.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
            this.bitsRowLayout.Name = "bitsRowLayout";
            this.bitsRowLayout.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.bitsRowLayout.RowCount = 2;
            this.bitsRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bitsRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.bitsRowLayout.Size = new System.Drawing.Size(244, 58);
            this.bitsRowLayout.TabIndex = 3;
            // 
            // dataBitsLabel
            // 
            this.dataBitsLabel.AutoSize = true;
            this.dataBitsLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.dataBitsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.dataBitsLabel.Location = new System.Drawing.Point(0, 0);
            this.dataBitsLabel.Margin = new System.Windows.Forms.Padding(0, 0, 6, 4);
            this.dataBitsLabel.Name = "dataBitsLabel";
            this.dataBitsLabel.Size = new System.Drawing.Size(54, 20);
            this.dataBitsLabel.TabIndex = 0;
            this.dataBitsLabel.Text = "数据位";
            // 
            // stopBitsLabel
            // 
            this.stopBitsLabel.AutoSize = true;
            this.stopBitsLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.stopBitsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.stopBitsLabel.Location = new System.Drawing.Point(128, 0);
            this.stopBitsLabel.Margin = new System.Windows.Forms.Padding(6, 0, 0, 4);
            this.stopBitsLabel.Name = "stopBitsLabel";
            this.stopBitsLabel.Size = new System.Drawing.Size(54, 20);
            this.stopBitsLabel.TabIndex = 1;
            this.stopBitsLabel.Text = "停止位";
            // 
            // dataBitsSelector
            // 
            this.dataBitsSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataBitsSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dataBitsSelector.FormattingEnabled = true;
            this.dataBitsSelector.Items.AddRange(new object[] {
            "5",
            "6",
            "7",
            "8"});
            this.dataBitsSelector.Location = new System.Drawing.Point(0, 25);
            this.dataBitsSelector.Margin = new System.Windows.Forms.Padding(0, 1, 6, 2);
            this.dataBitsSelector.Name = "dataBitsSelector";
            this.dataBitsSelector.Size = new System.Drawing.Size(116, 28);
            this.dataBitsSelector.TabIndex = 3;
            // 
            // stopBitsSelector
            // 
            this.stopBitsSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stopBitsSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.stopBitsSelector.FormattingEnabled = true;
            this.stopBitsSelector.Items.AddRange(new object[] {
            "1",
            "1.5",
            "2"});
            this.stopBitsSelector.Location = new System.Drawing.Point(128, 25);
            this.stopBitsSelector.Margin = new System.Windows.Forms.Padding(6, 1, 0, 2);
            this.stopBitsSelector.Name = "stopBitsSelector";
            this.stopBitsSelector.Size = new System.Drawing.Size(116, 28);
            this.stopBitsSelector.TabIndex = 4;
            // 
            // flowLabel
            // 
            this.flowLabel.AutoSize = true;
            this.flowLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.flowLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.flowLabel.Location = new System.Drawing.Point(0, 220);
            this.flowLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 2);
            this.flowLabel.Name = "flowLabel";
            this.flowLabel.Size = new System.Drawing.Size(39, 20);
            this.flowLabel.TabIndex = 6;
            this.flowLabel.Text = "流控";
            // 
            // flowRowPanel
            // 
            this.flowRowPanel.AutoSize = true;
            this.flowRowPanel.Controls.Add(this.noFlowToggle);
            this.flowRowPanel.Controls.Add(this.rtsFlowToggle);
            this.flowRowPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowRowPanel.Location = new System.Drawing.Point(0, 242);
            this.flowRowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowRowPanel.Name = "flowRowPanel";
            this.flowRowPanel.Size = new System.Drawing.Size(244, 32);
            this.flowRowPanel.TabIndex = 7;
            this.flowRowPanel.WrapContents = false;
            // 
            // noFlowToggle
            // 
            this.noFlowToggle.AutoSize = true;
            this.noFlowToggle.Checked = true;
            this.noFlowToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.noFlowToggle.Location = new System.Drawing.Point(0, 4);
            this.noFlowToggle.Margin = new System.Windows.Forms.Padding(0, 4, 20, 4);
            this.noFlowToggle.Name = "noFlowToggle";
            this.noFlowToggle.Size = new System.Drawing.Size(45, 24);
            this.noFlowToggle.TabIndex = 6;
            this.noFlowToggle.TabStop = true;
            this.noFlowToggle.Text = "无";
            this.noFlowToggle.UseVisualStyleBackColor = true;
            this.noFlowToggle.CheckedChanged += new System.EventHandler(this.FlowControl_CheckedChanged);
            // 
            // rtsFlowToggle
            // 
            this.rtsFlowToggle.AutoSize = true;
            this.rtsFlowToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rtsFlowToggle.Location = new System.Drawing.Point(65, 4);
            this.rtsFlowToggle.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.rtsFlowToggle.Name = "rtsFlowToggle";
            this.rtsFlowToggle.Size = new System.Drawing.Size(92, 24);
            this.rtsFlowToggle.TabIndex = 7;
            this.rtsFlowToggle.Text = "RTS/CTS";
            this.rtsFlowToggle.UseVisualStyleBackColor = true;
            this.rtsFlowToggle.CheckedChanged += new System.EventHandler(this.FlowControl_CheckedChanged);
            // 
            // linesLabel
            // 
            this.linesLabel.AutoSize = true;
            this.linesLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F);
            this.linesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.linesLabel.Location = new System.Drawing.Point(0, 288);
            this.linesLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 2);
            this.linesLabel.Name = "linesLabel";
            this.linesLabel.Size = new System.Drawing.Size(54, 20);
            this.linesLabel.TabIndex = 8;
            this.linesLabel.Text = "控制线";
            // 
            // linesRowPanel
            // 
            this.linesRowPanel.AutoSize = true;
            this.linesRowPanel.Controls.Add(this.dtrToggle);
            this.linesRowPanel.Controls.Add(this.rtsLineToggle);
            this.linesRowPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.linesRowPanel.Location = new System.Drawing.Point(0, 310);
            this.linesRowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.linesRowPanel.Name = "linesRowPanel";
            this.linesRowPanel.Size = new System.Drawing.Size(244, 32);
            this.linesRowPanel.TabIndex = 9;
            this.linesRowPanel.WrapContents = false;
            // 
            // dtrToggle
            // 
            this.dtrToggle.AutoSize = true;
            this.dtrToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.dtrToggle.Location = new System.Drawing.Point(0, 4);
            this.dtrToggle.Margin = new System.Windows.Forms.Padding(0, 4, 24, 4);
            this.dtrToggle.Name = "dtrToggle";
            this.dtrToggle.Size = new System.Drawing.Size(61, 24);
            this.dtrToggle.TabIndex = 8;
            this.dtrToggle.Text = "DTR";
            this.dtrToggle.UseVisualStyleBackColor = true;
            this.dtrToggle.CheckedChanged += new System.EventHandler(this.DtrToggle_CheckedChanged);
            // 
            // rtsLineToggle
            // 
            this.rtsLineToggle.AutoSize = true;
            this.rtsLineToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rtsLineToggle.Location = new System.Drawing.Point(85, 4);
            this.rtsLineToggle.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.rtsLineToggle.Name = "rtsLineToggle";
            this.rtsLineToggle.Size = new System.Drawing.Size(59, 24);
            this.rtsLineToggle.TabIndex = 9;
            this.rtsLineToggle.Text = "RTS";
            this.rtsLineToggle.UseVisualStyleBackColor = true;
            this.rtsLineToggle.CheckedChanged += new System.EventHandler(this.RtsLineToggle_CheckedChanged);
            // 
            // connectionFooterPanel
            // 
            this.connectionFooterPanel.BackColor = System.Drawing.Color.White;
            this.connectionFooterPanel.Controls.Add(this.connectButton);
            this.connectionFooterPanel.Controls.Add(this.connectionStatusBadge);
            this.connectionFooterPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.connectionFooterPanel.Location = new System.Drawing.Point(4, 575);
            this.connectionFooterPanel.Name = "connectionFooterPanel";
            this.connectionFooterPanel.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            this.connectionFooterPanel.Size = new System.Drawing.Size(268, 98);
            this.connectionFooterPanel.TabIndex = 2;
            // 
            // connectButton
            // 
            this.connectButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.connectButton.BorderColor = System.Drawing.Color.Transparent;
            this.connectButton.BorderThickness = 0F;
            this.connectButton.CornerRadius = 8;
            this.connectButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.connectButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.connectButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.connectButton.ForeColor = System.Drawing.Color.White;
            this.connectButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.connectButton.Location = new System.Drawing.Point(12, 8);
            this.connectButton.Name = "connectButton";
            this.connectButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.connectButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.connectButton.Size = new System.Drawing.Size(244, 40);
            this.connectButton.TabIndex = 0;
            this.connectButton.Text = "打开串口";
            this.connectButton.Click += new System.EventHandler(this.ToggleConnection);
            // 
            // connectionStatusBadge
            // 
            this.connectionStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.connectionStatusBadge.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.connectionStatusBadge.Controls.Add(this.connectionStatus);
            this.connectionStatusBadge.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.connectionStatusBadge.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.connectionStatusBadge.Location = new System.Drawing.Point(12, 58);
            this.connectionStatusBadge.Name = "connectionStatusBadge";
            this.connectionStatusBadge.Padding = new System.Windows.Forms.Padding(10, 2, 10, 2);
            this.connectionStatusBadge.Size = new System.Drawing.Size(244, 28);
            this.connectionStatusBadge.TabIndex = 1;
            // 
            // connectionStatus
            // 
            this.connectionStatus.AutoEllipsis = true;
            this.connectionStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.connectionStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.connectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.connectionStatus.Location = new System.Drawing.Point(10, 2);
            this.connectionStatus.Name = "connectionStatus";
            this.connectionStatus.Size = new System.Drawing.Size(224, 24);
            this.connectionStatus.TabIndex = 0;
            this.connectionStatus.Text = "●  未连接";
            this.connectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // connectionHeaderPanel
            // 
            this.connectionHeaderPanel.BackColor = System.Drawing.Color.White;
            this.connectionHeaderPanel.Controls.Add(this.connectionTitleLabel);
            this.connectionHeaderPanel.Controls.Add(this.defaultConfigButton);
            this.connectionHeaderPanel.Controls.Add(this.connectionSubtitleLabel);
            this.connectionHeaderPanel.Controls.Add(this.connectionHeaderDivider);
            this.connectionHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.connectionHeaderPanel.Location = new System.Drawing.Point(4, 3);
            this.connectionHeaderPanel.Name = "connectionHeaderPanel";
            this.connectionHeaderPanel.Size = new System.Drawing.Size(268, 58);
            this.connectionHeaderPanel.TabIndex = 0;
            // 
            // connectionTitleLabel
            // 
            this.connectionTitleLabel.AutoSize = true;
            this.connectionTitleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.connectionTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.connectionTitleLabel.Location = new System.Drawing.Point(12, 10);
            this.connectionTitleLabel.Name = "connectionTitleLabel";
            this.connectionTitleLabel.Size = new System.Drawing.Size(84, 25);
            this.connectionTitleLabel.TabIndex = 0;
            this.connectionTitleLabel.Text = "连接设置";
            // 
            // defaultConfigButton
            // 
            this.defaultConfigButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.defaultConfigButton.BackColor = System.Drawing.Color.White;
            this.defaultConfigButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.defaultConfigButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.defaultConfigButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.defaultConfigButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.defaultConfigButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.defaultConfigButton.Location = new System.Drawing.Point(184, 8);
            this.defaultConfigButton.Name = "defaultConfigButton";
            this.defaultConfigButton.NormalBackColor = System.Drawing.Color.White;
            this.defaultConfigButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.defaultConfigButton.Size = new System.Drawing.Size(72, 26);
            this.defaultConfigButton.TabIndex = 1;
            this.defaultConfigButton.Text = "默认配置";
            this.defaultConfigButton.Click += new System.EventHandler(this.DefaultConfigButton_Click);
            // 
            // connectionSubtitleLabel
            // 
            this.connectionSubtitleLabel.AutoSize = true;
            this.connectionSubtitleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.connectionSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.connectionSubtitleLabel.Location = new System.Drawing.Point(13, 35);
            this.connectionSubtitleLabel.Name = "connectionSubtitleLabel";
            this.connectionSubtitleLabel.Size = new System.Drawing.Size(135, 20);
            this.connectionSubtitleLabel.TabIndex = 2;
            this.connectionSubtitleLabel.Text = "配置串口与流控参数";
            // 
            // connectionHeaderDivider
            // 
            this.connectionHeaderDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.connectionHeaderDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.connectionHeaderDivider.Location = new System.Drawing.Point(0, 57);
            this.connectionHeaderDivider.Name = "connectionHeaderDivider";
            this.connectionHeaderDivider.Size = new System.Drawing.Size(268, 1);
            this.connectionHeaderDivider.TabIndex = 3;
            // 
            // utilitySplit
            // 
            this.utilitySplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.utilitySplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.utilitySplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.utilitySplit.Location = new System.Drawing.Point(0, 0);
            this.utilitySplit.Name = "utilitySplit";
            // 
            // utilitySplit.Panel1
            // 
            this.utilitySplit.Panel1.Controls.Add(this.consoleLayout);
            this.utilitySplit.Panel1MinSize = 400;
            // 
            // utilitySplit.Panel2
            // 
            this.utilitySplit.Panel2.Controls.Add(this.toolsPanel);
            this.utilitySplit.Panel2MinSize = 345;
            this.utilitySplit.Size = new System.Drawing.Size(946, 676);
            this.utilitySplit.SplitterDistance = 544;
            this.utilitySplit.SplitterWidth = 10;
            this.utilitySplit.TabIndex = 0;
            // 
            // consoleLayout
            // 
            this.consoleLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.consoleLayout.ColumnCount = 1;
            this.consoleLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.consoleLayout.Controls.Add(this.receivePanel, 0, 0);
            this.consoleLayout.Controls.Add(this.sendPanel, 0, 1);
            this.consoleLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.consoleLayout.Location = new System.Drawing.Point(0, 0);
            this.consoleLayout.Margin = new System.Windows.Forms.Padding(0);
            this.consoleLayout.Name = "consoleLayout";
            this.consoleLayout.RowCount = 2;
            this.consoleLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 63F));
            this.consoleLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.consoleLayout.Size = new System.Drawing.Size(544, 676);
            this.consoleLayout.TabIndex = 0;
            // 
            // receivePanel
            // 
            this.receivePanel.BackColor = System.Drawing.Color.White;
            this.receivePanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(238)))));
            this.receivePanel.Controls.Add(this.receiveBodyOuter);
            this.receivePanel.Controls.Add(this.receiveHeaderLayout);
            this.receivePanel.CornerRadius = 8;
            this.receivePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receivePanel.FillColor = System.Drawing.Color.White;
            this.receivePanel.Location = new System.Drawing.Point(0, 0);
            this.receivePanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.receivePanel.Name = "receivePanel";
            this.receivePanel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.receivePanel.Size = new System.Drawing.Size(544, 415);
            this.receivePanel.TabIndex = 0;
            // 
            // receiveBodyOuter
            // 
            this.receiveBodyOuter.BackColor = System.Drawing.Color.White;
            this.receiveBodyOuter.Controls.Add(this.receiveBoxHost);
            this.receiveBodyOuter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveBodyOuter.Location = new System.Drawing.Point(4, 85);
            this.receiveBodyOuter.Name = "receiveBodyOuter";
            this.receiveBodyOuter.Padding = new System.Windows.Forms.Padding(10);
            this.receiveBodyOuter.Size = new System.Drawing.Size(536, 327);
            this.receiveBodyOuter.TabIndex = 0;
            // 
            // receiveBoxHost
            // 
            this.receiveBoxHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.receiveBoxHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(240)))));
            this.receiveBoxHost.Controls.Add(this.receiveBox);
            this.receiveBoxHost.CornerRadius = 8;
            this.receiveBoxHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveBoxHost.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.receiveBoxHost.Location = new System.Drawing.Point(10, 10);
            this.receiveBoxHost.Name = "receiveBoxHost";
            this.receiveBoxHost.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.receiveBoxHost.Size = new System.Drawing.Size(516, 307);
            this.receiveBoxHost.TabIndex = 0;
            // 
            // receiveBox
            // 
            this.receiveBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.receiveBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.receiveBox.ContextMenuStrip = this.receiveContextMenu;
            this.receiveBox.DetectUrls = false;
            this.receiveBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveBox.Font = new System.Drawing.Font("Consolas", 10F);
            this.receiveBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.receiveBox.HideSelection = false;
            this.receiveBox.Location = new System.Drawing.Point(10, 8);
            this.receiveBox.Name = "receiveBox";
            this.receiveBox.ReadOnly = true;
            this.receiveBox.Size = new System.Drawing.Size(496, 291);
            this.receiveBox.TabIndex = 0;
            this.receiveBox.Text = "";
            this.receiveBox.WordWrap = false;
            // 
            // receiveContextMenu
            // 
            this.receiveContextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.receiveContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyMenuItem,
            this.selectAllMenuItem,
            this.menuSeparator1,
            this.saveMenuItem,
            this.clearMenuItem});
            this.receiveContextMenu.Name = "receiveContextMenu";
            this.receiveContextMenu.Size = new System.Drawing.Size(154, 106);
            // 
            // copyMenuItem
            // 
            this.copyMenuItem.Name = "copyMenuItem";
            this.copyMenuItem.Size = new System.Drawing.Size(153, 24);
            this.copyMenuItem.Text = "复制";
            this.copyMenuItem.Click += new System.EventHandler(this.CopyMenuItem_Click);
            // 
            // selectAllMenuItem
            // 
            this.selectAllMenuItem.Name = "selectAllMenuItem";
            this.selectAllMenuItem.Size = new System.Drawing.Size(153, 24);
            this.selectAllMenuItem.Text = "全选";
            this.selectAllMenuItem.Click += new System.EventHandler(this.SelectAllMenuItem_Click);
            // 
            // menuSeparator1
            // 
            this.menuSeparator1.Name = "menuSeparator1";
            this.menuSeparator1.Size = new System.Drawing.Size(150, 6);
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.Size = new System.Drawing.Size(153, 24);
            this.saveMenuItem.Text = "保存日志...";
            this.saveMenuItem.Click += new System.EventHandler(this.SaveLogButton_Click);
            // 
            // clearMenuItem
            // 
            this.clearMenuItem.Name = "clearMenuItem";
            this.clearMenuItem.Size = new System.Drawing.Size(153, 24);
            this.clearMenuItem.Text = "清空接收区";
            this.clearMenuItem.Click += new System.EventHandler(this.ClearReceiveButton_Click);
            // 
            // receiveHeaderLayout
            // 
            this.receiveHeaderLayout.BackColor = System.Drawing.Color.White;
            this.receiveHeaderLayout.ColumnCount = 1;
            this.receiveHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.receiveHeaderLayout.Controls.Add(this.receiveTitleBar, 0, 0);
            this.receiveHeaderLayout.Controls.Add(this.receiveDivider1, 0, 1);
            this.receiveHeaderLayout.Controls.Add(this.receiveToolbar, 0, 2);
            this.receiveHeaderLayout.Controls.Add(this.receiveDivider2, 0, 3);
            this.receiveHeaderLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.receiveHeaderLayout.Location = new System.Drawing.Point(4, 3);
            this.receiveHeaderLayout.Name = "receiveHeaderLayout";
            this.receiveHeaderLayout.RowCount = 4;
            this.receiveHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.receiveHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            this.receiveHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.receiveHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            this.receiveHeaderLayout.Size = new System.Drawing.Size(536, 82);
            this.receiveHeaderLayout.TabIndex = 1;
            // 
            // receiveTitleBar
            // 
            this.receiveTitleBar.BackColor = System.Drawing.Color.White;
            this.receiveTitleBar.Controls.Add(this.receiveTitleLabel);
            this.receiveTitleBar.Controls.Add(this.receiveActionsFlow);
            this.receiveTitleBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveTitleBar.Location = new System.Drawing.Point(0, 0);
            this.receiveTitleBar.Margin = new System.Windows.Forms.Padding(0);
            this.receiveTitleBar.Name = "receiveTitleBar";
            this.receiveTitleBar.Padding = new System.Windows.Forms.Padding(12, 0, 10, 0);
            this.receiveTitleBar.Size = new System.Drawing.Size(536, 42);
            this.receiveTitleBar.TabIndex = 0;
            // 
            // receiveTitleLabel
            // 
            this.receiveTitleLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.receiveTitleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.receiveTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.receiveTitleLabel.Location = new System.Drawing.Point(12, 0);
            this.receiveTitleLabel.Name = "receiveTitleLabel";
            this.receiveTitleLabel.Size = new System.Drawing.Size(64, 42);
            this.receiveTitleLabel.TabIndex = 0;
            this.receiveTitleLabel.Text = "接收区";
            this.receiveTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // receiveActionsFlow
            // 
            this.receiveActionsFlow.AutoSize = true;
            this.receiveActionsFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.receiveActionsFlow.Controls.Add(this.clearReceiveButton);
            this.receiveActionsFlow.Controls.Add(this.saveLogButton);
            this.receiveActionsFlow.Controls.Add(this.pauseDisplayButton);
            this.receiveActionsFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.receiveActionsFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.receiveActionsFlow.Location = new System.Drawing.Point(298, 0);
            this.receiveActionsFlow.Name = "receiveActionsFlow";
            this.receiveActionsFlow.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.receiveActionsFlow.Size = new System.Drawing.Size(228, 42);
            this.receiveActionsFlow.TabIndex = 1;
            this.receiveActionsFlow.WrapContents = false;
            // 
            // clearReceiveButton
            // 
            this.clearReceiveButton.BackColor = System.Drawing.Color.White;
            this.clearReceiveButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.clearReceiveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearReceiveButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.clearReceiveButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.clearReceiveButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.clearReceiveButton.Location = new System.Drawing.Point(170, 7);
            this.clearReceiveButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.clearReceiveButton.Name = "clearReceiveButton";
            this.clearReceiveButton.NormalBackColor = System.Drawing.Color.White;
            this.clearReceiveButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.clearReceiveButton.Size = new System.Drawing.Size(58, 28);
            this.clearReceiveButton.TabIndex = 2;
            this.clearReceiveButton.Text = "清空";
            this.clearReceiveButton.Click += new System.EventHandler(this.ClearReceiveButton_Click);
            // 
            // saveLogButton
            // 
            this.saveLogButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.saveLogButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.saveLogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveLogButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.saveLogButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.saveLogButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.saveLogButton.Location = new System.Drawing.Point(88, 7);
            this.saveLogButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.saveLogButton.Name = "saveLogButton";
            this.saveLogButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.saveLogButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.saveLogButton.Size = new System.Drawing.Size(76, 28);
            this.saveLogButton.TabIndex = 1;
            this.saveLogButton.Text = "保存日志";
            this.saveLogButton.Click += new System.EventHandler(this.SaveLogButton_Click);
            // 
            // pauseDisplayButton
            // 
            this.pauseDisplayButton.BackColor = System.Drawing.Color.White;
            this.pauseDisplayButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pauseDisplayButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pauseDisplayButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.pauseDisplayButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.pauseDisplayButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pauseDisplayButton.Location = new System.Drawing.Point(6, 7);
            this.pauseDisplayButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pauseDisplayButton.Name = "pauseDisplayButton";
            this.pauseDisplayButton.NormalBackColor = System.Drawing.Color.White;
            this.pauseDisplayButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pauseDisplayButton.Size = new System.Drawing.Size(76, 28);
            this.pauseDisplayButton.TabIndex = 0;
            this.pauseDisplayButton.Text = "暂停显示";
            this.pauseDisplayButton.Click += new System.EventHandler(this.PauseDisplayButton_Click);
            // 
            // receiveDivider1
            // 
            this.receiveDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.receiveDivider1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveDivider1.Location = new System.Drawing.Point(0, 42);
            this.receiveDivider1.Margin = new System.Windows.Forms.Padding(0);
            this.receiveDivider1.Name = "receiveDivider1";
            this.receiveDivider1.Size = new System.Drawing.Size(536, 1);
            this.receiveDivider1.TabIndex = 1;
            // 
            // receiveToolbar
            // 
            this.receiveToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.receiveToolbar.Controls.Add(this.hexReceiveToggle);
            this.receiveToolbar.Controls.Add(this.timestampToggle);
            this.receiveToolbar.Controls.Add(this.showTxEchoToggle);
            this.receiveToolbar.Controls.Add(this.wordWrapToggle);
            this.receiveToolbar.Controls.Add(this.encodingLabel);
            this.receiveToolbar.Controls.Add(this.encodingSelector);
            this.receiveToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveToolbar.Location = new System.Drawing.Point(0, 43);
            this.receiveToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.receiveToolbar.Name = "receiveToolbar";
            this.receiveToolbar.Padding = new System.Windows.Forms.Padding(10, 0, 6, 0);
            this.receiveToolbar.Size = new System.Drawing.Size(536, 38);
            this.receiveToolbar.TabIndex = 2;
            this.receiveToolbar.WrapContents = false;
            // 
            // hexReceiveToggle
            // 
            this.hexReceiveToggle.AutoSize = true;
            this.hexReceiveToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.hexReceiveToggle.Location = new System.Drawing.Point(10, 9);
            this.hexReceiveToggle.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.hexReceiveToggle.Name = "hexReceiveToggle";
            this.hexReceiveToggle.Size = new System.Drawing.Size(91, 24);
            this.hexReceiveToggle.TabIndex = 0;
            this.hexReceiveToggle.Text = "HEX显示";
            this.hexReceiveToggle.UseVisualStyleBackColor = true;
            // 
            // timestampToggle
            // 
            this.timestampToggle.AutoSize = true;
            this.timestampToggle.Checked = true;
            this.timestampToggle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.timestampToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.timestampToggle.Location = new System.Drawing.Point(109, 9);
            this.timestampToggle.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.timestampToggle.Name = "timestampToggle";
            this.timestampToggle.Size = new System.Drawing.Size(76, 24);
            this.timestampToggle.TabIndex = 1;
            this.timestampToggle.Text = "时间戳";
            this.timestampToggle.UseVisualStyleBackColor = true;
            // 
            // showTxEchoToggle
            // 
            this.showTxEchoToggle.AutoSize = true;
            this.showTxEchoToggle.Checked = true;
            this.showTxEchoToggle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showTxEchoToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.showTxEchoToggle.Location = new System.Drawing.Point(193, 9);
            this.showTxEchoToggle.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.showTxEchoToggle.Name = "showTxEchoToggle";
            this.showTxEchoToggle.Size = new System.Drawing.Size(91, 24);
            this.showTxEchoToggle.TabIndex = 2;
            this.showTxEchoToggle.Text = "显示发送";
            this.showTxEchoToggle.UseVisualStyleBackColor = true;
            // 
            // wordWrapToggle
            // 
            this.wordWrapToggle.AutoSize = true;
            this.wordWrapToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.wordWrapToggle.Location = new System.Drawing.Point(292, 9);
            this.wordWrapToggle.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.wordWrapToggle.Name = "wordWrapToggle";
            this.wordWrapToggle.Size = new System.Drawing.Size(91, 24);
            this.wordWrapToggle.TabIndex = 3;
            this.wordWrapToggle.Text = "自动换行";
            this.wordWrapToggle.UseVisualStyleBackColor = true;
            this.wordWrapToggle.CheckedChanged += new System.EventHandler(this.WordWrapToggle_CheckedChanged);
            // 
            // encodingLabel
            // 
            this.encodingLabel.AutoSize = true;
            this.encodingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.encodingLabel.Location = new System.Drawing.Point(393, 9);
            this.encodingLabel.Margin = new System.Windows.Forms.Padding(2, 9, 4, 0);
            this.encodingLabel.Name = "encodingLabel";
            this.encodingLabel.Size = new System.Drawing.Size(39, 20);
            this.encodingLabel.TabIndex = 4;
            this.encodingLabel.Text = "编码";
            // 
            // encodingSelector
            // 
            this.encodingSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.encodingSelector.FormattingEnabled = true;
            this.encodingSelector.Items.AddRange(new object[] {
            "UTF-8",
            "GBK",
            "ASCII"});
            this.encodingSelector.Location = new System.Drawing.Point(436, 6);
            this.encodingSelector.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.encodingSelector.Name = "encodingSelector";
            this.encodingSelector.Size = new System.Drawing.Size(68, 28);
            this.encodingSelector.TabIndex = 5;
            this.encodingSelector.SelectedIndexChanged += new System.EventHandler(this.EncodingSelector_SelectedIndexChanged);
            // 
            // receiveDivider2
            // 
            this.receiveDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.receiveDivider2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.receiveDivider2.Location = new System.Drawing.Point(0, 81);
            this.receiveDivider2.Margin = new System.Windows.Forms.Padding(0);
            this.receiveDivider2.Name = "receiveDivider2";
            this.receiveDivider2.Size = new System.Drawing.Size(536, 1);
            this.receiveDivider2.TabIndex = 3;
            // 
            // sendPanel
            // 
            this.sendPanel.BackColor = System.Drawing.Color.White;
            this.sendPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(238)))));
            this.sendPanel.Controls.Add(this.sendBodyLayout);
            this.sendPanel.Controls.Add(this.sendHeaderLayout);
            this.sendPanel.CornerRadius = 8;
            this.sendPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendPanel.FillColor = System.Drawing.Color.White;
            this.sendPanel.Location = new System.Drawing.Point(0, 425);
            this.sendPanel.Margin = new System.Windows.Forms.Padding(0);
            this.sendPanel.Name = "sendPanel";
            this.sendPanel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.sendPanel.Size = new System.Drawing.Size(544, 251);
            this.sendPanel.TabIndex = 1;
            // 
            // sendBodyLayout
            // 
            this.sendBodyLayout.BackColor = System.Drawing.Color.White;
            this.sendBodyLayout.ColumnCount = 2;
            this.sendBodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sendBodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.sendBodyLayout.Controls.Add(this.sendBoxHost, 0, 0);
            this.sendBodyLayout.Controls.Add(this.sendButton, 1, 0);
            this.sendBodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendBodyLayout.Location = new System.Drawing.Point(4, 83);
            this.sendBodyLayout.Name = "sendBodyLayout";
            this.sendBodyLayout.Padding = new System.Windows.Forms.Padding(10);
            this.sendBodyLayout.RowCount = 1;
            this.sendBodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sendBodyLayout.Size = new System.Drawing.Size(536, 165);
            this.sendBodyLayout.TabIndex = 0;
            // 
            // sendBoxHost
            // 
            this.sendBoxHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.sendBoxHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.sendBoxHost.Controls.Add(this.sendBox);
            this.sendBoxHost.CornerRadius = 8;
            this.sendBoxHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendBoxHost.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.sendBoxHost.Location = new System.Drawing.Point(10, 10);
            this.sendBoxHost.Margin = new System.Windows.Forms.Padding(0);
            this.sendBoxHost.Name = "sendBoxHost";
            this.sendBoxHost.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.sendBoxHost.Size = new System.Drawing.Size(406, 145);
            this.sendBoxHost.TabIndex = 0;
            // 
            // sendBox
            // 
            this.sendBox.AcceptsReturn = true;
            this.sendBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.sendBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sendBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendBox.Font = new System.Drawing.Font("Consolas", 10F);
            this.sendBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.sendBox.Location = new System.Drawing.Point(10, 8);
            this.sendBox.Margin = new System.Windows.Forms.Padding(0);
            this.sendBox.Multiline = true;
            this.sendBox.Name = "sendBox";
            this.sendBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.sendBox.Size = new System.Drawing.Size(386, 129);
            this.sendBox.TabIndex = 0;
            this.sendBox.Enter += new System.EventHandler(this.SendBox_Enter);
            this.sendBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SendBox_KeyDown);
            this.sendBox.Leave += new System.EventHandler(this.SendBox_Leave);
            // 
            // sendButton
            // 
            this.sendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.sendButton.BorderColor = System.Drawing.Color.Transparent;
            this.sendButton.BorderThickness = 0F;
            this.sendButton.CornerRadius = 8;
            this.sendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sendButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.sendButton.ForeColor = System.Drawing.Color.White;
            this.sendButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.sendButton.Location = new System.Drawing.Point(426, 10);
            this.sendButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.sendButton.Name = "sendButton";
            this.sendButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.sendButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.sendButton.Size = new System.Drawing.Size(100, 145);
            this.sendButton.TabIndex = 1;
            this.sendButton.Text = "发送\r\nCtrl+Enter";
            this.sendButton.Click += new System.EventHandler(this.SendData);
            // 
            // sendHeaderLayout
            // 
            this.sendHeaderLayout.BackColor = System.Drawing.Color.White;
            this.sendHeaderLayout.ColumnCount = 1;
            this.sendHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sendHeaderLayout.Controls.Add(this.sendTitleBar, 0, 0);
            this.sendHeaderLayout.Controls.Add(this.sendDivider1, 0, 1);
            this.sendHeaderLayout.Controls.Add(this.sendToolbar, 0, 2);
            this.sendHeaderLayout.Controls.Add(this.sendDivider2, 0, 3);
            this.sendHeaderLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.sendHeaderLayout.Location = new System.Drawing.Point(4, 3);
            this.sendHeaderLayout.Name = "sendHeaderLayout";
            this.sendHeaderLayout.RowCount = 4;
            this.sendHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.sendHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            this.sendHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.sendHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            this.sendHeaderLayout.Size = new System.Drawing.Size(536, 80);
            this.sendHeaderLayout.TabIndex = 1;
            // 
            // sendTitleBar
            // 
            this.sendTitleBar.BackColor = System.Drawing.Color.White;
            this.sendTitleBar.Controls.Add(this.sendTitleLabel);
            this.sendTitleBar.Controls.Add(this.historyFlow);
            this.sendTitleBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendTitleBar.Location = new System.Drawing.Point(0, 0);
            this.sendTitleBar.Margin = new System.Windows.Forms.Padding(0);
            this.sendTitleBar.Name = "sendTitleBar";
            this.sendTitleBar.Padding = new System.Windows.Forms.Padding(12, 0, 10, 0);
            this.sendTitleBar.Size = new System.Drawing.Size(536, 40);
            this.sendTitleBar.TabIndex = 0;
            // 
            // sendTitleLabel
            // 
            this.sendTitleLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sendTitleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.sendTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.sendTitleLabel.Location = new System.Drawing.Point(12, 0);
            this.sendTitleLabel.Name = "sendTitleLabel";
            this.sendTitleLabel.Size = new System.Drawing.Size(64, 40);
            this.sendTitleLabel.TabIndex = 0;
            this.sendTitleLabel.Text = "发送区";
            this.sendTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // historyFlow
            // 
            this.historyFlow.AutoSize = true;
            this.historyFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.historyFlow.Controls.Add(this.checksumLabel);
            this.historyFlow.Controls.Add(this.checksumModeSelector);
            this.historyFlow.Controls.Add(this.historyLabel);
            this.historyFlow.Controls.Add(this.sendHistorySelector);
            this.historyFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.historyFlow.Location = new System.Drawing.Point(188, 0);
            this.historyFlow.Name = "historyFlow";
            this.historyFlow.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.historyFlow.Size = new System.Drawing.Size(338, 40);
            this.historyFlow.TabIndex = 1;
            this.historyFlow.WrapContents = false;
            // 
            // checksumLabel
            // 
            this.checksumLabel.AutoSize = true;
            this.checksumLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.checksumLabel.Location = new System.Drawing.Point(0, 11);
            this.checksumLabel.Margin = new System.Windows.Forms.Padding(0, 4, 4, 0);
            this.checksumLabel.Name = "checksumLabel";
            this.checksumLabel.Size = new System.Drawing.Size(39, 20);
            this.checksumLabel.TabIndex = 0;
            this.checksumLabel.Text = "校验";
            // 
            // checksumModeSelector
            // 
            this.checksumModeSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.checksumModeSelector.DropDownWidth = 160;
            this.checksumModeSelector.FormattingEnabled = true;
            this.checksumModeSelector.Items.AddRange(new object[] {
            "无",
            "CRC16-Modbus(低前)",
            "CRC16-Modbus(高前)",
            "CRC16-CCITT",
            "XOR (异或)",
            "SUM8 (累加和)",
            "LRC",
            "CRC32"});
            this.checksumModeSelector.Location = new System.Drawing.Point(43, 7);
            this.checksumModeSelector.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.checksumModeSelector.Name = "checksumModeSelector";
            this.checksumModeSelector.Size = new System.Drawing.Size(118, 28);
            this.checksumModeSelector.TabIndex = 1;
            // 
            // historyLabel
            // 
            this.historyLabel.AutoSize = true;
            this.historyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.historyLabel.Location = new System.Drawing.Point(171, 11);
            this.historyLabel.Margin = new System.Windows.Forms.Padding(0, 4, 4, 0);
            this.historyLabel.Name = "historyLabel";
            this.historyLabel.Size = new System.Drawing.Size(39, 20);
            this.historyLabel.TabIndex = 2;
            this.historyLabel.Text = "历史";
            // 
            // sendHistorySelector
            // 
            this.sendHistorySelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sendHistorySelector.DropDownWidth = 220;
            this.sendHistorySelector.FormattingEnabled = true;
            this.sendHistorySelector.Location = new System.Drawing.Point(214, 7);
            this.sendHistorySelector.Margin = new System.Windows.Forms.Padding(0);
            this.sendHistorySelector.Name = "sendHistorySelector";
            this.sendHistorySelector.Size = new System.Drawing.Size(124, 28);
            this.sendHistorySelector.TabIndex = 3;
            this.sendHistorySelector.SelectedIndexChanged += new System.EventHandler(this.SendHistorySelector_SelectedIndexChanged);
            // 
            // sendDivider1
            // 
            this.sendDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.sendDivider1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendDivider1.Location = new System.Drawing.Point(0, 40);
            this.sendDivider1.Margin = new System.Windows.Forms.Padding(0);
            this.sendDivider1.Name = "sendDivider1";
            this.sendDivider1.Size = new System.Drawing.Size(536, 1);
            this.sendDivider1.TabIndex = 1;
            // 
            // sendToolbar
            // 
            this.sendToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.sendToolbar.Controls.Add(this.hexSendToggle);
            this.sendToolbar.Controls.Add(this.lineEndingLabel);
            this.sendToolbar.Controls.Add(this.lineEndingSelector);
            this.sendToolbar.Controls.Add(this.timerSendToggle);
            this.sendToolbar.Controls.Add(this.timerIntervalInput);
            this.sendToolbar.Controls.Add(this.timerUnitLabel);
            this.sendToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendToolbar.Location = new System.Drawing.Point(0, 41);
            this.sendToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.sendToolbar.Name = "sendToolbar";
            this.sendToolbar.Padding = new System.Windows.Forms.Padding(12, 0, 10, 0);
            this.sendToolbar.Size = new System.Drawing.Size(536, 38);
            this.sendToolbar.TabIndex = 2;
            this.sendToolbar.WrapContents = false;
            // 
            // hexSendToggle
            // 
            this.hexSendToggle.AutoSize = true;
            this.hexSendToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.hexSendToggle.Location = new System.Drawing.Point(12, 9);
            this.hexSendToggle.Margin = new System.Windows.Forms.Padding(0, 9, 16, 0);
            this.hexSendToggle.Name = "hexSendToggle";
            this.hexSendToggle.Size = new System.Drawing.Size(91, 24);
            this.hexSendToggle.TabIndex = 0;
            this.hexSendToggle.Text = "HEX发送";
            this.hexSendToggle.UseVisualStyleBackColor = true;
            this.hexSendToggle.CheckedChanged += new System.EventHandler(this.HexSendToggle_CheckedChanged);
            // 
            // lineEndingLabel
            // 
            this.lineEndingLabel.AutoSize = true;
            this.lineEndingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lineEndingLabel.Location = new System.Drawing.Point(119, 10);
            this.lineEndingLabel.Margin = new System.Windows.Forms.Padding(0, 10, 5, 0);
            this.lineEndingLabel.Name = "lineEndingLabel";
            this.lineEndingLabel.Size = new System.Drawing.Size(39, 20);
            this.lineEndingLabel.TabIndex = 1;
            this.lineEndingLabel.Text = "行尾";
            // 
            // lineEndingSelector
            // 
            this.lineEndingSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lineEndingSelector.FormattingEnabled = true;
            this.lineEndingSelector.Items.AddRange(new object[] {
            "无",
            "CRLF (\\r\\n)",
            "LF (\\n)",
            "CR (\\r)"});
            this.lineEndingSelector.Location = new System.Drawing.Point(163, 6);
            this.lineEndingSelector.Margin = new System.Windows.Forms.Padding(0, 6, 16, 0);
            this.lineEndingSelector.Name = "lineEndingSelector";
            this.lineEndingSelector.Size = new System.Drawing.Size(102, 28);
            this.lineEndingSelector.TabIndex = 2;
            // 
            // timerSendToggle
            // 
            this.timerSendToggle.AutoSize = true;
            this.timerSendToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.timerSendToggle.Location = new System.Drawing.Point(281, 9);
            this.timerSendToggle.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            this.timerSendToggle.Name = "timerSendToggle";
            this.timerSendToggle.Size = new System.Drawing.Size(91, 24);
            this.timerSendToggle.TabIndex = 3;
            this.timerSendToggle.Text = "定时发送";
            this.timerSendToggle.UseVisualStyleBackColor = true;
            this.timerSendToggle.CheckedChanged += new System.EventHandler(this.TimerSendToggle_CheckedChanged);
            // 
            // timerIntervalInput
            // 
            this.timerIntervalInput.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.timerIntervalInput.Location = new System.Drawing.Point(378, 7);
            this.timerIntervalInput.Margin = new System.Windows.Forms.Padding(0, 7, 5, 0);
            this.timerIntervalInput.Maximum = new decimal(new int[] {
            3600000,
            0,
            0,
            0});
            this.timerIntervalInput.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.timerIntervalInput.Name = "timerIntervalInput";
            this.timerIntervalInput.Size = new System.Drawing.Size(70, 27);
            this.timerIntervalInput.TabIndex = 4;
            this.timerIntervalInput.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.timerIntervalInput.ValueChanged += new System.EventHandler(this.TimerIntervalInput_ValueChanged);
            // 
            // timerUnitLabel
            // 
            this.timerUnitLabel.AutoSize = true;
            this.timerUnitLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.timerUnitLabel.Location = new System.Drawing.Point(453, 10);
            this.timerUnitLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.timerUnitLabel.Name = "timerUnitLabel";
            this.timerUnitLabel.Size = new System.Drawing.Size(30, 20);
            this.timerUnitLabel.TabIndex = 5;
            this.timerUnitLabel.Text = "ms";
            // 
            // sendDivider2
            // 
            this.sendDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.sendDivider2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendDivider2.Location = new System.Drawing.Point(0, 79);
            this.sendDivider2.Margin = new System.Windows.Forms.Padding(0);
            this.sendDivider2.Name = "sendDivider2";
            this.sendDivider2.Size = new System.Drawing.Size(536, 1);
            this.sendDivider2.TabIndex = 3;
            // 
            // toolsPanel
            // 
            this.toolsPanel.BackColor = System.Drawing.Color.White;
            this.toolsPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(238)))));
            this.toolsPanel.Controls.Add(this.toolsTabControl);
            this.toolsPanel.CornerRadius = 8;
            this.toolsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolsPanel.FillColor = System.Drawing.Color.White;
            this.toolsPanel.Location = new System.Drawing.Point(0, 0);
            this.toolsPanel.Name = "toolsPanel";
            this.toolsPanel.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.toolsPanel.Size = new System.Drawing.Size(392, 676);
            this.toolsPanel.TabIndex = 0;
            // 
            // toolsTabControl
            // 
            this.toolsTabControl.Controls.Add(this.quickSendTabPage);
            this.toolsTabControl.Controls.Add(this.autoReplyTabPage);
            this.toolsTabControl.Controls.Add(this.checksumTabPage);
            this.toolsTabControl.Controls.Add(this.plotterTabPage);
            this.toolsTabControl.Controls.Add(this.protocolTabPage);
            this.toolsTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolsTabControl.Location = new System.Drawing.Point(6, 5);
            this.toolsTabControl.Name = "toolsTabControl";
            this.toolsTabControl.Padding = new System.Drawing.Point(5, 3);
            this.toolsTabControl.SelectedIndex = 0;
            this.toolsTabControl.Size = new System.Drawing.Size(380, 666);
            this.toolsTabControl.TabIndex = 0;
            // 
            // quickSendTabPage
            // 
            this.quickSendTabPage.BackColor = System.Drawing.Color.White;
            this.quickSendTabPage.Controls.Add(this.quickSendLayout);
            this.quickSendTabPage.Location = new System.Drawing.Point(4, 29);
            this.quickSendTabPage.Name = "quickSendTabPage";
            this.quickSendTabPage.Padding = new System.Windows.Forms.Padding(6);
            this.quickSendTabPage.Size = new System.Drawing.Size(372, 633);
            this.quickSendTabPage.TabIndex = 0;
            this.quickSendTabPage.Text = "快捷指令";
            // 
            // quickSendLayout
            // 
            this.quickSendLayout.ColumnCount = 1;
            this.quickSendLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.quickSendLayout.Controls.Add(this.quickTopBar, 0, 0);
            this.quickSendLayout.Controls.Add(this.quickGridHost, 0, 1);
            this.quickSendLayout.Controls.Add(this.quickBottomBar, 0, 2);
            this.quickSendLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickSendLayout.Location = new System.Drawing.Point(6, 6);
            this.quickSendLayout.Name = "quickSendLayout";
            this.quickSendLayout.RowCount = 3;
            this.quickSendLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.quickSendLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.quickSendLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.quickSendLayout.Size = new System.Drawing.Size(360, 621);
            this.quickSendLayout.TabIndex = 0;
            // 
            // quickTopBar
            // 
            this.quickTopBar.Controls.Add(this.addQuickCmdButton);
            this.quickTopBar.Controls.Add(this.removeQuickCmdButton);
            this.quickTopBar.Controls.Add(this.moveUpQuickCmdButton);
            this.quickTopBar.Controls.Add(this.moveDownQuickCmdButton);
            this.quickTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickTopBar.Location = new System.Drawing.Point(0, 0);
            this.quickTopBar.Margin = new System.Windows.Forms.Padding(0);
            this.quickTopBar.Name = "quickTopBar";
            this.quickTopBar.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.quickTopBar.Size = new System.Drawing.Size(360, 36);
            this.quickTopBar.TabIndex = 0;
            this.quickTopBar.WrapContents = false;
            // 
            // addQuickCmdButton
            // 
            this.addQuickCmdButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addQuickCmdButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addQuickCmdButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addQuickCmdButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.addQuickCmdButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.addQuickCmdButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.addQuickCmdButton.Location = new System.Drawing.Point(0, 3);
            this.addQuickCmdButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.addQuickCmdButton.Name = "addQuickCmdButton";
            this.addQuickCmdButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addQuickCmdButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addQuickCmdButton.Size = new System.Drawing.Size(66, 27);
            this.addQuickCmdButton.TabIndex = 0;
            this.addQuickCmdButton.Text = "+ 添加";
            this.addQuickCmdButton.Click += new System.EventHandler(this.AddQuickCmdButton_Click);
            // 
            // removeQuickCmdButton
            // 
            this.removeQuickCmdButton.BackColor = System.Drawing.Color.White;
            this.removeQuickCmdButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.removeQuickCmdButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removeQuickCmdButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.removeQuickCmdButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.removeQuickCmdButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.removeQuickCmdButton.Location = new System.Drawing.Point(72, 3);
            this.removeQuickCmdButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.removeQuickCmdButton.Name = "removeQuickCmdButton";
            this.removeQuickCmdButton.NormalBackColor = System.Drawing.Color.White;
            this.removeQuickCmdButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.removeQuickCmdButton.Size = new System.Drawing.Size(54, 27);
            this.removeQuickCmdButton.TabIndex = 1;
            this.removeQuickCmdButton.Text = "移除";
            this.removeQuickCmdButton.Click += new System.EventHandler(this.RemoveQuickCmdButton_Click);
            // 
            // moveUpQuickCmdButton
            // 
            this.moveUpQuickCmdButton.BackColor = System.Drawing.Color.White;
            this.moveUpQuickCmdButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.moveUpQuickCmdButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.moveUpQuickCmdButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.moveUpQuickCmdButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.moveUpQuickCmdButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.moveUpQuickCmdButton.Location = new System.Drawing.Point(132, 3);
            this.moveUpQuickCmdButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.moveUpQuickCmdButton.Name = "moveUpQuickCmdButton";
            this.moveUpQuickCmdButton.NormalBackColor = System.Drawing.Color.White;
            this.moveUpQuickCmdButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.moveUpQuickCmdButton.Size = new System.Drawing.Size(52, 27);
            this.moveUpQuickCmdButton.TabIndex = 2;
            this.moveUpQuickCmdButton.Text = "上移";
            this.moveUpQuickCmdButton.Click += new System.EventHandler(this.MoveUpQuickCmdButton_Click);
            // 
            // moveDownQuickCmdButton
            // 
            this.moveDownQuickCmdButton.BackColor = System.Drawing.Color.White;
            this.moveDownQuickCmdButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.moveDownQuickCmdButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.moveDownQuickCmdButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.moveDownQuickCmdButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.moveDownQuickCmdButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.moveDownQuickCmdButton.Location = new System.Drawing.Point(190, 3);
            this.moveDownQuickCmdButton.Margin = new System.Windows.Forms.Padding(0);
            this.moveDownQuickCmdButton.Name = "moveDownQuickCmdButton";
            this.moveDownQuickCmdButton.NormalBackColor = System.Drawing.Color.White;
            this.moveDownQuickCmdButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.moveDownQuickCmdButton.Size = new System.Drawing.Size(52, 27);
            this.moveDownQuickCmdButton.TabIndex = 3;
            this.moveDownQuickCmdButton.Text = "下移";
            this.moveDownQuickCmdButton.Click += new System.EventHandler(this.MoveDownQuickCmdButton_Click);
            // 
            // quickGridHost
            // 
            this.quickGridHost.BackColor = System.Drawing.Color.White;
            this.quickGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.quickGridHost.Controls.Add(this.quickCommandsGrid);
            this.quickGridHost.CornerRadius = 6;
            this.quickGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickGridHost.FillColor = System.Drawing.Color.White;
            this.quickGridHost.Location = new System.Drawing.Point(0, 38);
            this.quickGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.quickGridHost.Name = "quickGridHost";
            this.quickGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.quickGridHost.Size = new System.Drawing.Size(360, 539);
            this.quickGridHost.TabIndex = 1;
            // 
            // quickCommandsGrid
            // 
            this.quickCommandsGrid.AllowUserToAddRows = false;
            this.quickCommandsGrid.AllowUserToDeleteRows = false;
            this.quickCommandsGrid.AllowUserToResizeRows = false;
            this.quickCommandsGrid.BackgroundColor = System.Drawing.Color.White;
            this.quickCommandsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.quickCommandsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.quickCommandsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.quickCommandsGrid.ColumnHeadersHeight = 30;
            this.quickCommandsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.quickEnabledColumn,
            this.quickNameColumn,
            this.quickHexColumn,
            this.quickPayloadColumn,
            this.quickSendActionColumn});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.quickCommandsGrid.DefaultCellStyle = dataGridViewCellStyle2;
            this.quickCommandsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickCommandsGrid.EnableHeadersVisualStyles = false;
            this.quickCommandsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.quickCommandsGrid.Location = new System.Drawing.Point(3, 3);
            this.quickCommandsGrid.MultiSelect = false;
            this.quickCommandsGrid.Name = "quickCommandsGrid";
            this.quickCommandsGrid.RowHeadersVisible = false;
            this.quickCommandsGrid.RowHeadersWidth = 51;
            this.quickCommandsGrid.RowTemplate.Height = 28;
            this.quickCommandsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.quickCommandsGrid.Size = new System.Drawing.Size(354, 533);
            this.quickCommandsGrid.TabIndex = 0;
            this.quickCommandsGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.QuickCommandsGrid_CellContentClick);
            // 
            // quickEnabledColumn
            // 
            this.quickEnabledColumn.HeaderText = "选";
            this.quickEnabledColumn.MinimumWidth = 6;
            this.quickEnabledColumn.Name = "quickEnabledColumn";
            this.quickEnabledColumn.Width = 38;
            // 
            // quickNameColumn
            // 
            this.quickNameColumn.HeaderText = "名称";
            this.quickNameColumn.MinimumWidth = 6;
            this.quickNameColumn.Name = "quickNameColumn";
            this.quickNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quickNameColumn.Width = 72;
            // 
            // quickHexColumn
            // 
            this.quickHexColumn.HeaderText = "HEX";
            this.quickHexColumn.MinimumWidth = 6;
            this.quickHexColumn.Name = "quickHexColumn";
            this.quickHexColumn.Width = 42;
            // 
            // quickPayloadColumn
            // 
            this.quickPayloadColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.quickPayloadColumn.HeaderText = "发送内容";
            this.quickPayloadColumn.MinimumWidth = 6;
            this.quickPayloadColumn.Name = "quickPayloadColumn";
            this.quickPayloadColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // quickSendActionColumn
            // 
            this.quickSendActionColumn.HeaderText = "操作";
            this.quickSendActionColumn.MinimumWidth = 6;
            this.quickSendActionColumn.Name = "quickSendActionColumn";
            this.quickSendActionColumn.Text = "发送";
            this.quickSendActionColumn.UseColumnTextForButtonValue = true;
            this.quickSendActionColumn.Width = 48;
            // 
            // quickBottomBar
            // 
            this.quickBottomBar.Controls.Add(this.batchIntervalLabel);
            this.quickBottomBar.Controls.Add(this.batchIntervalInput);
            this.quickBottomBar.Controls.Add(this.batchUnitLabel);
            this.quickBottomBar.Controls.Add(this.batchSendButton);
            this.quickBottomBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickBottomBar.Location = new System.Drawing.Point(0, 579);
            this.quickBottomBar.Margin = new System.Windows.Forms.Padding(0);
            this.quickBottomBar.Name = "quickBottomBar";
            this.quickBottomBar.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.quickBottomBar.Size = new System.Drawing.Size(360, 42);
            this.quickBottomBar.TabIndex = 2;
            this.quickBottomBar.WrapContents = false;
            // 
            // batchIntervalLabel
            // 
            this.batchIntervalLabel.AutoSize = true;
            this.batchIntervalLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.batchIntervalLabel.Location = new System.Drawing.Point(0, 13);
            this.batchIntervalLabel.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
            this.batchIntervalLabel.Name = "batchIntervalLabel";
            this.batchIntervalLabel.Size = new System.Drawing.Size(39, 20);
            this.batchIntervalLabel.TabIndex = 0;
            this.batchIntervalLabel.Text = "间隔";
            // 
            // batchIntervalInput
            // 
            this.batchIntervalInput.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.batchIntervalInput.Location = new System.Drawing.Point(43, 10);
            this.batchIntervalInput.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this.batchIntervalInput.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.batchIntervalInput.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.batchIntervalInput.Name = "batchIntervalInput";
            this.batchIntervalInput.Size = new System.Drawing.Size(64, 27);
            this.batchIntervalInput.TabIndex = 1;
            this.batchIntervalInput.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // batchUnitLabel
            // 
            this.batchUnitLabel.AutoSize = true;
            this.batchUnitLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.batchUnitLabel.Location = new System.Drawing.Point(111, 13);
            this.batchUnitLabel.Margin = new System.Windows.Forms.Padding(0, 6, 12, 0);
            this.batchUnitLabel.Name = "batchUnitLabel";
            this.batchUnitLabel.Size = new System.Drawing.Size(30, 20);
            this.batchUnitLabel.TabIndex = 2;
            this.batchUnitLabel.Text = "ms";
            // 
            // batchSendButton
            // 
            this.batchSendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.batchSendButton.BorderColor = System.Drawing.Color.Transparent;
            this.batchSendButton.BorderThickness = 0F;
            this.batchSendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.batchSendButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.batchSendButton.ForeColor = System.Drawing.Color.White;
            this.batchSendButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.batchSendButton.Location = new System.Drawing.Point(153, 7);
            this.batchSendButton.Margin = new System.Windows.Forms.Padding(0);
            this.batchSendButton.Name = "batchSendButton";
            this.batchSendButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.batchSendButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.batchSendButton.Size = new System.Drawing.Size(112, 29);
            this.batchSendButton.TabIndex = 3;
            this.batchSendButton.Text = "顺序发送勾选";
            this.batchSendButton.Click += new System.EventHandler(this.BatchSendButton_Click);
            // 
            // autoReplyTabPage
            // 
            this.autoReplyTabPage.BackColor = System.Drawing.Color.White;
            this.autoReplyTabPage.Controls.Add(this.autoReplyLayout);
            this.autoReplyTabPage.Location = new System.Drawing.Point(4, 25);
            this.autoReplyTabPage.Name = "autoReplyTabPage";
            this.autoReplyTabPage.Padding = new System.Windows.Forms.Padding(6);
            this.autoReplyTabPage.Size = new System.Drawing.Size(372, 637);
            this.autoReplyTabPage.TabIndex = 1;
            this.autoReplyTabPage.Text = "自动应答";
            // 
            // autoReplyLayout
            // 
            this.autoReplyLayout.ColumnCount = 1;
            this.autoReplyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.autoReplyLayout.Controls.Add(this.autoReplyTopBar, 0, 0);
            this.autoReplyLayout.Controls.Add(this.autoReplyTriggerLabel, 0, 1);
            this.autoReplyLayout.Controls.Add(this.templatesGridHost, 0, 2);
            this.autoReplyLayout.Controls.Add(this.templateButtonsFlow, 0, 3);
            this.autoReplyLayout.Controls.Add(this.autoReplyHintLabel, 0, 4);
            this.autoReplyLayout.Controls.Add(this.replyFramesGridHost, 0, 5);
            this.autoReplyLayout.Controls.Add(this.frameButtonsFlow, 0, 6);
            this.autoReplyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.autoReplyLayout.Location = new System.Drawing.Point(6, 6);
            this.autoReplyLayout.Name = "autoReplyLayout";
            this.autoReplyLayout.RowCount = 7;
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.autoReplyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.autoReplyLayout.Size = new System.Drawing.Size(360, 625);
            this.autoReplyLayout.TabIndex = 0;
            // 
            // autoReplyTopBar
            // 
            this.autoReplyTopBar.Controls.Add(this.autoReplyToggle);
            this.autoReplyTopBar.Controls.Add(this.importExportFlow);
            this.autoReplyTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.autoReplyTopBar.Location = new System.Drawing.Point(0, 0);
            this.autoReplyTopBar.Margin = new System.Windows.Forms.Padding(0);
            this.autoReplyTopBar.Name = "autoReplyTopBar";
            this.autoReplyTopBar.Size = new System.Drawing.Size(360, 34);
            this.autoReplyTopBar.TabIndex = 0;
            // 
            // autoReplyToggle
            // 
            this.autoReplyToggle.AutoSize = true;
            this.autoReplyToggle.Dock = System.Windows.Forms.DockStyle.Left;
            this.autoReplyToggle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.autoReplyToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.autoReplyToggle.Location = new System.Drawing.Point(0, 0);
            this.autoReplyToggle.Name = "autoReplyToggle";
            this.autoReplyToggle.Padding = new System.Windows.Forms.Padding(2, 4, 0, 0);
            this.autoReplyToggle.Size = new System.Drawing.Size(123, 34);
            this.autoReplyToggle.TabIndex = 0;
            this.autoReplyToggle.Text = "启用自动应答";
            this.autoReplyToggle.UseVisualStyleBackColor = true;
            this.autoReplyToggle.CheckedChanged += new System.EventHandler(this.AutoReplyToggle_CheckedChanged);
            // 
            // importExportFlow
            // 
            this.importExportFlow.AutoSize = true;
            this.importExportFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.importExportFlow.Controls.Add(this.exportTemplatesButton);
            this.importExportFlow.Controls.Add(this.importTemplatesButton);
            this.importExportFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.importExportFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.importExportFlow.Location = new System.Drawing.Point(244, 0);
            this.importExportFlow.Name = "importExportFlow";
            this.importExportFlow.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.importExportFlow.Size = new System.Drawing.Size(116, 34);
            this.importExportFlow.TabIndex = 1;
            this.importExportFlow.WrapContents = false;
            // 
            // exportTemplatesButton
            // 
            this.exportTemplatesButton.BackColor = System.Drawing.Color.White;
            this.exportTemplatesButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.exportTemplatesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exportTemplatesButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.exportTemplatesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.exportTemplatesButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.exportTemplatesButton.Location = new System.Drawing.Point(64, 3);
            this.exportTemplatesButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.exportTemplatesButton.Name = "exportTemplatesButton";
            this.exportTemplatesButton.NormalBackColor = System.Drawing.Color.White;
            this.exportTemplatesButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.exportTemplatesButton.Size = new System.Drawing.Size(52, 26);
            this.exportTemplatesButton.TabIndex = 0;
            this.exportTemplatesButton.Text = "导出";
            this.exportTemplatesButton.Click += new System.EventHandler(this.ExportTemplatesButton_Click);
            // 
            // importTemplatesButton
            // 
            this.importTemplatesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.importTemplatesButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.importTemplatesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.importTemplatesButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.importTemplatesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.importTemplatesButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.importTemplatesButton.Location = new System.Drawing.Point(6, 3);
            this.importTemplatesButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.importTemplatesButton.Name = "importTemplatesButton";
            this.importTemplatesButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.importTemplatesButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.importTemplatesButton.Size = new System.Drawing.Size(52, 26);
            this.importTemplatesButton.TabIndex = 1;
            this.importTemplatesButton.Text = "导入";
            this.importTemplatesButton.Click += new System.EventHandler(this.ImportTemplatesButton_Click);
            // 
            // autoReplyTriggerLabel
            // 
            this.autoReplyTriggerLabel.AutoSize = true;
            this.autoReplyTriggerLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.autoReplyTriggerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.autoReplyTriggerLabel.Location = new System.Drawing.Point(2, 37);
            this.autoReplyTriggerLabel.Margin = new System.Windows.Forms.Padding(2, 3, 0, 0);
            this.autoReplyTriggerLabel.Name = "autoReplyTriggerLabel";
            this.autoReplyTriggerLabel.Size = new System.Drawing.Size(232, 19);
            this.autoReplyTriggerLabel.TabIndex = 1;
            this.autoReplyTriggerLabel.Text = "应答模板（HEX 支持 ?? 通配符）";
            // 
            // templatesGridHost
            // 
            this.templatesGridHost.BackColor = System.Drawing.Color.White;
            this.templatesGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.templatesGridHost.Controls.Add(this.templatesGrid);
            this.templatesGridHost.CornerRadius = 6;
            this.templatesGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.templatesGridHost.FillColor = System.Drawing.Color.White;
            this.templatesGridHost.Location = new System.Drawing.Point(0, 58);
            this.templatesGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.templatesGridHost.Name = "templatesGridHost";
            this.templatesGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.templatesGridHost.Size = new System.Drawing.Size(360, 205);
            this.templatesGridHost.TabIndex = 2;
            // 
            // templatesGrid
            // 
            this.templatesGrid.AllowUserToAddRows = false;
            this.templatesGrid.AllowUserToDeleteRows = false;
            this.templatesGrid.AllowUserToResizeRows = false;
            this.templatesGrid.BackgroundColor = System.Drawing.Color.White;
            this.templatesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.templatesGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.templatesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.templatesGrid.ColumnHeadersHeight = 28;
            this.templatesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.templateEnabledColumn,
            this.templateNameColumn,
            this.templateAsciiColumn,
            this.templateTriggerColumn,
            this.templateHitCountColumn});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.templatesGrid.DefaultCellStyle = dataGridViewCellStyle4;
            this.templatesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.templatesGrid.EnableHeadersVisualStyles = false;
            this.templatesGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.templatesGrid.Location = new System.Drawing.Point(3, 3);
            this.templatesGrid.MultiSelect = false;
            this.templatesGrid.Name = "templatesGrid";
            this.templatesGrid.RowHeadersVisible = false;
            this.templatesGrid.RowHeadersWidth = 51;
            this.templatesGrid.RowTemplate.Height = 26;
            this.templatesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.templatesGrid.Size = new System.Drawing.Size(354, 199);
            this.templatesGrid.TabIndex = 0;
            this.templatesGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.TemplatesGrid_CellValueChanged);
            this.templatesGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.TemplatesGrid_CurrentCellDirtyStateChanged);
            this.templatesGrid.SelectionChanged += new System.EventHandler(this.TemplatesGrid_SelectionChanged);
            // 
            // templateEnabledColumn
            // 
            this.templateEnabledColumn.HeaderText = "启用";
            this.templateEnabledColumn.MinimumWidth = 6;
            this.templateEnabledColumn.Name = "templateEnabledColumn";
            this.templateEnabledColumn.Width = 44;
            // 
            // templateNameColumn
            // 
            this.templateNameColumn.HeaderText = "模板名";
            this.templateNameColumn.MinimumWidth = 6;
            this.templateNameColumn.Name = "templateNameColumn";
            this.templateNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.templateNameColumn.Width = 64;
            // 
            // templateAsciiColumn
            // 
            this.templateAsciiColumn.HeaderText = "文本";
            this.templateAsciiColumn.MinimumWidth = 6;
            this.templateAsciiColumn.Name = "templateAsciiColumn";
            this.templateAsciiColumn.Width = 44;
            // 
            // templateTriggerColumn
            // 
            this.templateTriggerColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.templateTriggerColumn.HeaderText = "触发内容";
            this.templateTriggerColumn.MinimumWidth = 6;
            this.templateTriggerColumn.Name = "templateTriggerColumn";
            this.templateTriggerColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // templateHitCountColumn
            // 
            this.templateHitCountColumn.HeaderText = "命中";
            this.templateHitCountColumn.MinimumWidth = 6;
            this.templateHitCountColumn.Name = "templateHitCountColumn";
            this.templateHitCountColumn.ReadOnly = true;
            this.templateHitCountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.templateHitCountColumn.Width = 44;
            // 
            // templateButtonsFlow
            // 
            this.templateButtonsFlow.Controls.Add(this.addTemplateButton);
            this.templateButtonsFlow.Controls.Add(this.removeTemplateButton);
            this.templateButtonsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.templateButtonsFlow.Location = new System.Drawing.Point(0, 265);
            this.templateButtonsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.templateButtonsFlow.Name = "templateButtonsFlow";
            this.templateButtonsFlow.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.templateButtonsFlow.Size = new System.Drawing.Size(360, 36);
            this.templateButtonsFlow.TabIndex = 3;
            this.templateButtonsFlow.WrapContents = false;
            // 
            // addTemplateButton
            // 
            this.addTemplateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addTemplateButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addTemplateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addTemplateButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.addTemplateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.addTemplateButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.addTemplateButton.Location = new System.Drawing.Point(0, 3);
            this.addTemplateButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.addTemplateButton.Name = "addTemplateButton";
            this.addTemplateButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addTemplateButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addTemplateButton.Size = new System.Drawing.Size(104, 27);
            this.addTemplateButton.TabIndex = 0;
            this.addTemplateButton.Text = "+ 添加模板";
            this.addTemplateButton.Click += new System.EventHandler(this.AddTemplateButton_Click);
            // 
            // removeTemplateButton
            // 
            this.removeTemplateButton.BackColor = System.Drawing.Color.White;
            this.removeTemplateButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.removeTemplateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removeTemplateButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.removeTemplateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.removeTemplateButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.removeTemplateButton.Location = new System.Drawing.Point(112, 3);
            this.removeTemplateButton.Margin = new System.Windows.Forms.Padding(0);
            this.removeTemplateButton.Name = "removeTemplateButton";
            this.removeTemplateButton.NormalBackColor = System.Drawing.Color.White;
            this.removeTemplateButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.removeTemplateButton.Size = new System.Drawing.Size(92, 27);
            this.removeTemplateButton.TabIndex = 1;
            this.removeTemplateButton.Text = "移除模板";
            this.removeTemplateButton.Click += new System.EventHandler(this.RemoveTemplateButton_Click);
            // 
            // autoReplyHintLabel
            // 
            this.autoReplyHintLabel.AutoSize = true;
            this.autoReplyHintLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.autoReplyHintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.autoReplyHintLabel.Location = new System.Drawing.Point(2, 306);
            this.autoReplyHintLabel.Margin = new System.Windows.Forms.Padding(2, 5, 0, 0);
            this.autoReplyHintLabel.Name = "autoReplyHintLabel";
            this.autoReplyHintLabel.Size = new System.Drawing.Size(234, 19);
            this.autoReplyHintLabel.TabIndex = 4;
            this.autoReplyHintLabel.Text = "应答序列（按等待时间依次发送）";
            // 
            // replyFramesGridHost
            // 
            this.replyFramesGridHost.BackColor = System.Drawing.Color.White;
            this.replyFramesGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.replyFramesGridHost.Controls.Add(this.replyFramesGrid);
            this.replyFramesGridHost.CornerRadius = 6;
            this.replyFramesGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replyFramesGridHost.FillColor = System.Drawing.Color.White;
            this.replyFramesGridHost.Location = new System.Drawing.Point(0, 327);
            this.replyFramesGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.replyFramesGridHost.Name = "replyFramesGridHost";
            this.replyFramesGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.replyFramesGridHost.Size = new System.Drawing.Size(360, 262);
            this.replyFramesGridHost.TabIndex = 5;
            // 
            // replyFramesGrid
            // 
            this.replyFramesGrid.AllowUserToAddRows = false;
            this.replyFramesGrid.AllowUserToDeleteRows = false;
            this.replyFramesGrid.AllowUserToResizeRows = false;
            this.replyFramesGrid.BackgroundColor = System.Drawing.Color.White;
            this.replyFramesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.replyFramesGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.replyFramesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.replyFramesGrid.ColumnHeadersHeight = 28;
            this.replyFramesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.replyDelayColumn,
            this.replyDataColumn});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.replyFramesGrid.DefaultCellStyle = dataGridViewCellStyle6;
            this.replyFramesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replyFramesGrid.EnableHeadersVisualStyles = false;
            this.replyFramesGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.replyFramesGrid.Location = new System.Drawing.Point(3, 3);
            this.replyFramesGrid.MultiSelect = false;
            this.replyFramesGrid.Name = "replyFramesGrid";
            this.replyFramesGrid.RowHeadersVisible = false;
            this.replyFramesGrid.RowHeadersWidth = 51;
            this.replyFramesGrid.RowTemplate.Height = 26;
            this.replyFramesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.replyFramesGrid.Size = new System.Drawing.Size(354, 256);
            this.replyFramesGrid.TabIndex = 0;
            // 
            // replyDelayColumn
            // 
            this.replyDelayColumn.HeaderText = "等待 (ms)";
            this.replyDelayColumn.MinimumWidth = 6;
            this.replyDelayColumn.Name = "replyDelayColumn";
            this.replyDelayColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.replyDelayColumn.Width = 86;
            // 
            // replyDataColumn
            // 
            this.replyDataColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.replyDataColumn.HeaderText = "应答数据帧 (HEX)";
            this.replyDataColumn.MinimumWidth = 6;
            this.replyDataColumn.Name = "replyDataColumn";
            this.replyDataColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // frameButtonsFlow
            // 
            this.frameButtonsFlow.Controls.Add(this.addReplyFrameButton);
            this.frameButtonsFlow.Controls.Add(this.removeReplyFrameButton);
            this.frameButtonsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.frameButtonsFlow.Location = new System.Drawing.Point(0, 591);
            this.frameButtonsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.frameButtonsFlow.Name = "frameButtonsFlow";
            this.frameButtonsFlow.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.frameButtonsFlow.Size = new System.Drawing.Size(360, 34);
            this.frameButtonsFlow.TabIndex = 6;
            this.frameButtonsFlow.WrapContents = false;
            // 
            // addReplyFrameButton
            // 
            this.addReplyFrameButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addReplyFrameButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addReplyFrameButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addReplyFrameButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.addReplyFrameButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.addReplyFrameButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.addReplyFrameButton.Location = new System.Drawing.Point(0, 3);
            this.addReplyFrameButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.addReplyFrameButton.Name = "addReplyFrameButton";
            this.addReplyFrameButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addReplyFrameButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addReplyFrameButton.Size = new System.Drawing.Size(104, 27);
            this.addReplyFrameButton.TabIndex = 0;
            this.addReplyFrameButton.Text = "+ 添加应答帧";
            this.addReplyFrameButton.Click += new System.EventHandler(this.AddReplyFrameButton_Click);
            // 
            // removeReplyFrameButton
            // 
            this.removeReplyFrameButton.BackColor = System.Drawing.Color.White;
            this.removeReplyFrameButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.removeReplyFrameButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removeReplyFrameButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.removeReplyFrameButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.removeReplyFrameButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.removeReplyFrameButton.Location = new System.Drawing.Point(112, 3);
            this.removeReplyFrameButton.Margin = new System.Windows.Forms.Padding(0);
            this.removeReplyFrameButton.Name = "removeReplyFrameButton";
            this.removeReplyFrameButton.NormalBackColor = System.Drawing.Color.White;
            this.removeReplyFrameButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.removeReplyFrameButton.Size = new System.Drawing.Size(92, 27);
            this.removeReplyFrameButton.TabIndex = 1;
            this.removeReplyFrameButton.Text = "移除选中帧";
            this.removeReplyFrameButton.Click += new System.EventHandler(this.RemoveReplyFrameButton_Click);
            // 
            // checksumTabPage
            // 
            this.checksumTabPage.BackColor = System.Drawing.Color.White;
            this.checksumTabPage.Controls.Add(this.checksumLayout);
            this.checksumTabPage.Location = new System.Drawing.Point(4, 25);
            this.checksumTabPage.Name = "checksumTabPage";
            this.checksumTabPage.Padding = new System.Windows.Forms.Padding(6);
            this.checksumTabPage.Size = new System.Drawing.Size(372, 637);
            this.checksumTabPage.TabIndex = 2;
            this.checksumTabPage.Text = "校验计算";
            // 
            // checksumLayout
            // 
            this.checksumLayout.ColumnCount = 1;
            this.checksumLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.checksumLayout.Controls.Add(this.checksumTopBar, 0, 0);
            this.checksumLayout.Controls.Add(this.checksumInputHost, 0, 1);
            this.checksumLayout.Controls.Add(this.checksumStatusLabel, 0, 2);
            this.checksumLayout.Controls.Add(this.checksumGridHost, 0, 3);
            this.checksumLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumLayout.Location = new System.Drawing.Point(6, 6);
            this.checksumLayout.Name = "checksumLayout";
            this.checksumLayout.RowCount = 4;
            this.checksumLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.checksumLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.checksumLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.checksumLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.checksumLayout.Size = new System.Drawing.Size(360, 625);
            this.checksumLayout.TabIndex = 0;
            // 
            // checksumTopBar
            // 
            this.checksumTopBar.Controls.Add(this.checksumInputLabel);
            this.checksumTopBar.Controls.Add(this.checksumActionsFlow);
            this.checksumTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumTopBar.Location = new System.Drawing.Point(0, 0);
            this.checksumTopBar.Margin = new System.Windows.Forms.Padding(0);
            this.checksumTopBar.Name = "checksumTopBar";
            this.checksumTopBar.Size = new System.Drawing.Size(360, 34);
            this.checksumTopBar.TabIndex = 0;
            // 
            // checksumInputLabel
            // 
            this.checksumInputLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.checksumInputLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.checksumInputLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.checksumInputLabel.Location = new System.Drawing.Point(0, 0);
            this.checksumInputLabel.Name = "checksumInputLabel";
            this.checksumInputLabel.Size = new System.Drawing.Size(110, 34);
            this.checksumInputLabel.TabIndex = 0;
            this.checksumInputLabel.Text = "输入 HEX 数据";
            this.checksumInputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checksumActionsFlow
            // 
            this.checksumActionsFlow.AutoSize = true;
            this.checksumActionsFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.checksumActionsFlow.Controls.Add(this.clearChecksumButton);
            this.checksumActionsFlow.Controls.Add(this.syncFromSendButton);
            this.checksumActionsFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.checksumActionsFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.checksumActionsFlow.Location = new System.Drawing.Point(198, 0);
            this.checksumActionsFlow.Name = "checksumActionsFlow";
            this.checksumActionsFlow.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.checksumActionsFlow.Size = new System.Drawing.Size(162, 34);
            this.checksumActionsFlow.TabIndex = 1;
            this.checksumActionsFlow.WrapContents = false;
            // 
            // clearChecksumButton
            // 
            this.clearChecksumButton.BackColor = System.Drawing.Color.White;
            this.clearChecksumButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.clearChecksumButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearChecksumButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.clearChecksumButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.clearChecksumButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.clearChecksumButton.Location = new System.Drawing.Point(110, 3);
            this.clearChecksumButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.clearChecksumButton.Name = "clearChecksumButton";
            this.clearChecksumButton.NormalBackColor = System.Drawing.Color.White;
            this.clearChecksumButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.clearChecksumButton.Size = new System.Drawing.Size(52, 26);
            this.clearChecksumButton.TabIndex = 1;
            this.clearChecksumButton.Text = "清空";
            this.clearChecksumButton.Click += new System.EventHandler(this.ClearChecksumButton_Click);
            // 
            // syncFromSendButton
            // 
            this.syncFromSendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.syncFromSendButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.syncFromSendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.syncFromSendButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.syncFromSendButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.syncFromSendButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.syncFromSendButton.Location = new System.Drawing.Point(6, 3);
            this.syncFromSendButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.syncFromSendButton.Name = "syncFromSendButton";
            this.syncFromSendButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.syncFromSendButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.syncFromSendButton.Size = new System.Drawing.Size(98, 26);
            this.syncFromSendButton.TabIndex = 0;
            this.syncFromSendButton.Text = "从发送区导入";
            this.syncFromSendButton.Click += new System.EventHandler(this.SyncFromSendButton_Click);
            // 
            // checksumInputHost
            // 
            this.checksumInputHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.checksumInputHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.checksumInputHost.Controls.Add(this.checksumInputBox);
            this.checksumInputHost.CornerRadius = 6;
            this.checksumInputHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumInputHost.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.checksumInputHost.Location = new System.Drawing.Point(0, 36);
            this.checksumInputHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.checksumInputHost.Name = "checksumInputHost";
            this.checksumInputHost.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.checksumInputHost.Size = new System.Drawing.Size(360, 86);
            this.checksumInputHost.TabIndex = 1;
            // 
            // checksumInputBox
            // 
            this.checksumInputBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.checksumInputBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checksumInputBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumInputBox.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.checksumInputBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.checksumInputBox.Location = new System.Drawing.Point(8, 6);
            this.checksumInputBox.Multiline = true;
            this.checksumInputBox.Name = "checksumInputBox";
            this.checksumInputBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.checksumInputBox.Size = new System.Drawing.Size(344, 74);
            this.checksumInputBox.TabIndex = 0;
            this.checksumInputBox.TextChanged += new System.EventHandler(this.ChecksumInputBox_TextChanged);
            // 
            // checksumStatusLabel
            // 
            this.checksumStatusLabel.AutoEllipsis = true;
            this.checksumStatusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumStatusLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.checksumStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.checksumStatusLabel.Location = new System.Drawing.Point(2, 126);
            this.checksumStatusLabel.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.checksumStatusLabel.Name = "checksumStatusLabel";
            this.checksumStatusLabel.Size = new System.Drawing.Size(358, 24);
            this.checksumStatusLabel.TabIndex = 2;
            this.checksumStatusLabel.Text = "输入 HEX 后实时计算，点“填充”写入发送区";
            this.checksumStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checksumGridHost
            // 
            this.checksumGridHost.BackColor = System.Drawing.Color.White;
            this.checksumGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.checksumGridHost.Controls.Add(this.checksumResultsGrid);
            this.checksumGridHost.CornerRadius = 6;
            this.checksumGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumGridHost.FillColor = System.Drawing.Color.White;
            this.checksumGridHost.Location = new System.Drawing.Point(0, 152);
            this.checksumGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.checksumGridHost.Name = "checksumGridHost";
            this.checksumGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.checksumGridHost.Size = new System.Drawing.Size(360, 471);
            this.checksumGridHost.TabIndex = 3;
            // 
            // checksumResultsGrid
            // 
            this.checksumResultsGrid.AllowUserToAddRows = false;
            this.checksumResultsGrid.AllowUserToDeleteRows = false;
            this.checksumResultsGrid.AllowUserToResizeRows = false;
            this.checksumResultsGrid.BackgroundColor = System.Drawing.Color.White;
            this.checksumResultsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checksumResultsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.checksumResultsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.checksumResultsGrid.ColumnHeadersHeight = 30;
            this.checksumResultsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.checksumAlgoColumn,
            this.checksumHexColumn,
            this.checksumApplyColumn});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.checksumResultsGrid.DefaultCellStyle = dataGridViewCellStyle8;
            this.checksumResultsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checksumResultsGrid.EnableHeadersVisualStyles = false;
            this.checksumResultsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(239)))), ((int)(((byte)(245)))));
            this.checksumResultsGrid.Location = new System.Drawing.Point(3, 3);
            this.checksumResultsGrid.MultiSelect = false;
            this.checksumResultsGrid.Name = "checksumResultsGrid";
            this.checksumResultsGrid.ReadOnly = true;
            this.checksumResultsGrid.RowHeadersVisible = false;
            this.checksumResultsGrid.RowHeadersWidth = 51;
            this.checksumResultsGrid.RowTemplate.Height = 30;
            this.checksumResultsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.checksumResultsGrid.Size = new System.Drawing.Size(354, 465);
            this.checksumResultsGrid.TabIndex = 0;
            this.checksumResultsGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ChecksumResultsGrid_CellContentClick);
            // 
            // checksumAlgoColumn
            // 
            this.checksumAlgoColumn.HeaderText = "算法";
            this.checksumAlgoColumn.MinimumWidth = 6;
            this.checksumAlgoColumn.Name = "checksumAlgoColumn";
            this.checksumAlgoColumn.ReadOnly = true;
            this.checksumAlgoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.checksumAlgoColumn.Width = 136;
            // 
            // checksumHexColumn
            // 
            this.checksumHexColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.checksumHexColumn.HeaderText = "结果 (HEX)";
            this.checksumHexColumn.MinimumWidth = 6;
            this.checksumHexColumn.Name = "checksumHexColumn";
            this.checksumHexColumn.ReadOnly = true;
            this.checksumHexColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // checksumApplyColumn
            // 
            this.checksumApplyColumn.HeaderText = "操作";
            this.checksumApplyColumn.MinimumWidth = 6;
            this.checksumApplyColumn.Name = "checksumApplyColumn";
            this.checksumApplyColumn.ReadOnly = true;
            this.checksumApplyColumn.Text = "填充";
            this.checksumApplyColumn.UseColumnTextForButtonValue = true;
            this.checksumApplyColumn.Width = 48;
            // 
            // plotterTabPage
            // 
            this.plotterTabPage.BackColor = System.Drawing.Color.White;
            this.plotterTabPage.Controls.Add(this.plotterLayout);
            this.plotterTabPage.Location = new System.Drawing.Point(4, 25);
            this.plotterTabPage.Name = "plotterTabPage";
            this.plotterTabPage.Padding = new System.Windows.Forms.Padding(6);
            this.plotterTabPage.Size = new System.Drawing.Size(372, 637);
            this.plotterTabPage.TabIndex = 3;
            this.plotterTabPage.Text = "实时波形";
            // 
            // plotterLayout
            // 
            this.plotterLayout.ColumnCount = 1;
            this.plotterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plotterLayout.Controls.Add(this.plotterTopBar, 0, 0);
            this.plotterLayout.Controls.Add(this.waveformPlotHost, 0, 1);
            this.plotterLayout.Controls.Add(this.plotterBottomBar, 0, 2);
            this.plotterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plotterLayout.Location = new System.Drawing.Point(6, 6);
            this.plotterLayout.Name = "plotterLayout";
            this.plotterLayout.RowCount = 3;
            this.plotterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.plotterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plotterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.plotterLayout.Size = new System.Drawing.Size(360, 625);
            this.plotterLayout.TabIndex = 0;
            // 
            // plotterTopBar
            // 
            this.plotterTopBar.Controls.Add(this.plotEnableToggle);
            this.plotterTopBar.Controls.Add(this.plotPauseButton);
            this.plotterTopBar.Controls.Add(this.plotClearButton);
            this.plotterTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plotterTopBar.Location = new System.Drawing.Point(0, 0);
            this.plotterTopBar.Margin = new System.Windows.Forms.Padding(0);
            this.plotterTopBar.Name = "plotterTopBar";
            this.plotterTopBar.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.plotterTopBar.Size = new System.Drawing.Size(360, 36);
            this.plotterTopBar.TabIndex = 0;
            this.plotterTopBar.WrapContents = false;
            // 
            // plotEnableToggle
            // 
            this.plotEnableToggle.AutoSize = true;
            this.plotEnableToggle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.plotEnableToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.plotEnableToggle.Location = new System.Drawing.Point(2, 6);
            this.plotEnableToggle.Margin = new System.Windows.Forms.Padding(2, 3, 12, 0);
            this.plotEnableToggle.Name = "plotEnableToggle";
            this.plotEnableToggle.Size = new System.Drawing.Size(91, 23);
            this.plotEnableToggle.TabIndex = 0;
            this.plotEnableToggle.Text = "启用绘图";
            this.plotEnableToggle.UseVisualStyleBackColor = true;
            // 
            // plotPauseButton
            // 
            this.plotPauseButton.BackColor = System.Drawing.Color.White;
            this.plotPauseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.plotPauseButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.plotPauseButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.plotPauseButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.plotPauseButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.plotPauseButton.Location = new System.Drawing.Point(105, 3);
            this.plotPauseButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.plotPauseButton.Name = "plotPauseButton";
            this.plotPauseButton.NormalBackColor = System.Drawing.Color.White;
            this.plotPauseButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.plotPauseButton.Size = new System.Drawing.Size(60, 26);
            this.plotPauseButton.TabIndex = 1;
            this.plotPauseButton.Text = "暂停";
            this.plotPauseButton.Click += new System.EventHandler(this.PlotPauseButton_Click);
            // 
            // plotClearButton
            // 
            this.plotClearButton.BackColor = System.Drawing.Color.White;
            this.plotClearButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.plotClearButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.plotClearButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.plotClearButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.plotClearButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.plotClearButton.Location = new System.Drawing.Point(171, 3);
            this.plotClearButton.Margin = new System.Windows.Forms.Padding(0);
            this.plotClearButton.Name = "plotClearButton";
            this.plotClearButton.NormalBackColor = System.Drawing.Color.White;
            this.plotClearButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.plotClearButton.Size = new System.Drawing.Size(56, 26);
            this.plotClearButton.TabIndex = 2;
            this.plotClearButton.Text = "清空";
            this.plotClearButton.Click += new System.EventHandler(this.PlotClearButton_Click);
            // 
            // waveformPlotHost
            // 
            this.waveformPlotHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.waveformPlotHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.waveformPlotHost.Controls.Add(this.waveformPlot);
            this.waveformPlotHost.CornerRadius = 6;
            this.waveformPlotHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveformPlotHost.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.waveformPlotHost.Location = new System.Drawing.Point(0, 38);
            this.waveformPlotHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.waveformPlotHost.Name = "waveformPlotHost";
            this.waveformPlotHost.Padding = new System.Windows.Forms.Padding(4);
            this.waveformPlotHost.Size = new System.Drawing.Size(360, 547);
            this.waveformPlotHost.TabIndex = 1;
            // 
            // waveformPlot
            // 
            this.waveformPlot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.waveformPlot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveformPlot.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.waveformPlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.waveformPlot.Location = new System.Drawing.Point(4, 4);
            this.waveformPlot.Name = "waveformPlot";
            this.waveformPlot.Size = new System.Drawing.Size(352, 539);
            this.waveformPlot.TabIndex = 0;
            // 
            // plotterBottomBar
            // 
            this.plotterBottomBar.Controls.Add(this.plotPointsLabel);
            this.plotterBottomBar.Controls.Add(this.plotPointsSelector);
            this.plotterBottomBar.Controls.Add(this.exportPlotCsvButton);
            this.plotterBottomBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plotterBottomBar.Location = new System.Drawing.Point(0, 587);
            this.plotterBottomBar.Margin = new System.Windows.Forms.Padding(0);
            this.plotterBottomBar.Name = "plotterBottomBar";
            this.plotterBottomBar.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.plotterBottomBar.Size = new System.Drawing.Size(360, 38);
            this.plotterBottomBar.TabIndex = 2;
            this.plotterBottomBar.WrapContents = false;
            // 
            // plotPointsLabel
            // 
            this.plotPointsLabel.AutoSize = true;
            this.plotPointsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.plotPointsLabel.Location = new System.Drawing.Point(0, 11);
            this.plotPointsLabel.Margin = new System.Windows.Forms.Padding(0, 5, 5, 0);
            this.plotPointsLabel.Name = "plotPointsLabel";
            this.plotPointsLabel.Size = new System.Drawing.Size(39, 20);
            this.plotPointsLabel.TabIndex = 0;
            this.plotPointsLabel.Text = "点数";
            // 
            // plotPointsSelector
            // 
            this.plotPointsSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.plotPointsSelector.FormattingEnabled = true;
            this.plotPointsSelector.Items.AddRange(new object[] {
            "200",
            "500",
            "1000"});
            this.plotPointsSelector.Location = new System.Drawing.Point(44, 6);
            this.plotPointsSelector.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.plotPointsSelector.Name = "plotPointsSelector";
            this.plotPointsSelector.Size = new System.Drawing.Size(68, 28);
            this.plotPointsSelector.TabIndex = 1;
            this.plotPointsSelector.SelectedIndexChanged += new System.EventHandler(this.PlotPointsSelector_SelectedIndexChanged);
            // 
            // exportPlotCsvButton
            // 
            this.exportPlotCsvButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.exportPlotCsvButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.exportPlotCsvButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exportPlotCsvButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.exportPlotCsvButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.exportPlotCsvButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.exportPlotCsvButton.Location = new System.Drawing.Point(124, 6);
            this.exportPlotCsvButton.Margin = new System.Windows.Forms.Padding(0);
            this.exportPlotCsvButton.Name = "exportPlotCsvButton";
            this.exportPlotCsvButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.exportPlotCsvButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.exportPlotCsvButton.Size = new System.Drawing.Size(86, 27);
            this.exportPlotCsvButton.TabIndex = 2;
            this.exportPlotCsvButton.Text = "导出 CSV";
            this.exportPlotCsvButton.Click += new System.EventHandler(this.ExportPlotCsvButton_Click);
            // 
            // protocolTabPage
            // 
            this.protocolTabPage.BackColor = System.Drawing.Color.White;
            this.protocolTabPage.Controls.Add(this.protocolLayout);
            this.protocolTabPage.Location = new System.Drawing.Point(4, 25);
            this.protocolTabPage.Name = "protocolTabPage";
            this.protocolTabPage.Padding = new System.Windows.Forms.Padding(4);
            this.protocolTabPage.Size = new System.Drawing.Size(372, 637);
            this.protocolTabPage.TabIndex = 4;
            this.protocolTabPage.Text = "协议解析";
            // 
            // protocolLayout
            // 
            this.protocolLayout.ColumnCount = 1;
            this.protocolLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLayout.Controls.Add(this.protocolTopBar, 0, 0);
            this.protocolLayout.Controls.Add(this.protocolInnerTabs, 0, 1);
            this.protocolLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLayout.Location = new System.Drawing.Point(4, 4);
            this.protocolLayout.Name = "protocolLayout";
            this.protocolLayout.RowCount = 2;
            this.protocolLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.protocolLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLayout.Size = new System.Drawing.Size(364, 629);
            this.protocolLayout.TabIndex = 0;
            // 
            // protocolTopBar
            // 
            this.protocolTopBar.Controls.Add(this.protocolEnableToggle);
            this.protocolTopBar.Controls.Add(this.protocolDisplayModeLabel);
            this.protocolTopBar.Controls.Add(this.protocolDisplayModeSelector);
            this.protocolTopBar.Controls.Add(this.protocolImportButton);
            this.protocolTopBar.Controls.Add(this.protocolExportButton);
            this.protocolTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolTopBar.Location = new System.Drawing.Point(0, 0);
            this.protocolTopBar.Margin = new System.Windows.Forms.Padding(0);
            this.protocolTopBar.Name = "protocolTopBar";
            this.protocolTopBar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.protocolTopBar.Size = new System.Drawing.Size(364, 36);
            this.protocolTopBar.TabIndex = 0;
            this.protocolTopBar.WrapContents = false;
            // 
            // protocolEnableToggle
            // 
            this.protocolEnableToggle.AutoSize = true;
            this.protocolEnableToggle.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.protocolEnableToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.protocolEnableToggle.Location = new System.Drawing.Point(2, 6);
            this.protocolEnableToggle.Margin = new System.Windows.Forms.Padding(2, 4, 6, 0);
            this.protocolEnableToggle.Name = "protocolEnableToggle";
            this.protocolEnableToggle.Size = new System.Drawing.Size(91, 23);
            this.protocolEnableToggle.TabIndex = 0;
            this.protocolEnableToggle.Text = "启用解析";
            this.protocolEnableToggle.UseVisualStyleBackColor = true;
            this.protocolEnableToggle.CheckedChanged += new System.EventHandler(this.ProtocolEnableToggle_CheckedChanged);
            // 
            // protocolDisplayModeLabel
            // 
            this.protocolDisplayModeLabel.AutoSize = true;
            this.protocolDisplayModeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.protocolDisplayModeLabel.Location = new System.Drawing.Point(99, 8);
            this.protocolDisplayModeLabel.Margin = new System.Windows.Forms.Padding(0, 6, 3, 0);
            this.protocolDisplayModeLabel.Name = "protocolDisplayModeLabel";
            this.protocolDisplayModeLabel.Size = new System.Drawing.Size(39, 20);
            this.protocolDisplayModeLabel.TabIndex = 1;
            this.protocolDisplayModeLabel.Text = "显示";
            // 
            // protocolDisplayModeSelector
            // 
            this.protocolDisplayModeSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.protocolDisplayModeSelector.DropDownWidth = 116;
            this.protocolDisplayModeSelector.FormattingEnabled = true;
            this.protocolDisplayModeSelector.Items.AddRange(new object[] {
            "接收区+面板",
            "仅接收区",
            "仅面板"});
            this.protocolDisplayModeSelector.Location = new System.Drawing.Point(141, 4);
            this.protocolDisplayModeSelector.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.protocolDisplayModeSelector.Name = "protocolDisplayModeSelector";
            this.protocolDisplayModeSelector.Size = new System.Drawing.Size(96, 28);
            this.protocolDisplayModeSelector.TabIndex = 2;
            // 
            // protocolImportButton
            // 
            this.protocolImportButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.protocolImportButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.protocolImportButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.protocolImportButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.protocolImportButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.protocolImportButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.protocolImportButton.Location = new System.Drawing.Point(243, 3);
            this.protocolImportButton.Margin = new System.Windows.Forms.Padding(0, 1, 5, 0);
            this.protocolImportButton.Name = "protocolImportButton";
            this.protocolImportButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.protocolImportButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.protocolImportButton.Size = new System.Drawing.Size(46, 26);
            this.protocolImportButton.TabIndex = 3;
            this.protocolImportButton.Text = "导入";
            this.protocolImportButton.Click += new System.EventHandler(this.ProtocolImportButton_Click);
            // 
            // protocolExportButton
            // 
            this.protocolExportButton.BackColor = System.Drawing.Color.White;
            this.protocolExportButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.protocolExportButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.protocolExportButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.protocolExportButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.protocolExportButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.protocolExportButton.Location = new System.Drawing.Point(294, 3);
            this.protocolExportButton.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.protocolExportButton.Name = "protocolExportButton";
            this.protocolExportButton.NormalBackColor = System.Drawing.Color.White;
            this.protocolExportButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.protocolExportButton.Size = new System.Drawing.Size(46, 26);
            this.protocolExportButton.TabIndex = 4;
            this.protocolExportButton.Text = "导出";
            this.protocolExportButton.Click += new System.EventHandler(this.ProtocolExportButton_Click);
            // 
            // protocolInnerTabs
            // 
            this.protocolInnerTabs.Controls.Add(this.protocolConfigSubTab);
            this.protocolInnerTabs.Controls.Add(this.protocolLogSubTab);
            this.protocolInnerTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolInnerTabs.Location = new System.Drawing.Point(0, 36);
            this.protocolInnerTabs.Margin = new System.Windows.Forms.Padding(0);
            this.protocolInnerTabs.Name = "protocolInnerTabs";
            this.protocolInnerTabs.SelectedIndex = 0;
            this.protocolInnerTabs.Size = new System.Drawing.Size(364, 593);
            this.protocolInnerTabs.TabIndex = 1;
            // 
            // protocolConfigSubTab
            // 
            this.protocolConfigSubTab.BackColor = System.Drawing.Color.White;
            this.protocolConfigSubTab.Controls.Add(this.protocolConfigLayout);
            this.protocolConfigSubTab.Location = new System.Drawing.Point(4, 29);
            this.protocolConfigSubTab.Name = "protocolConfigSubTab";
            this.protocolConfigSubTab.Padding = new System.Windows.Forms.Padding(4);
            this.protocolConfigSubTab.Size = new System.Drawing.Size(356, 560);
            this.protocolConfigSubTab.TabIndex = 0;
            this.protocolConfigSubTab.Text = "协议表配置";
            // 
            // protocolConfigLayout
            // 
            this.protocolConfigLayout.ColumnCount = 1;
            this.protocolConfigLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolConfigLayout.Controls.Add(this.protocolRulesHeaderLabel, 0, 0);
            this.protocolConfigLayout.Controls.Add(this.protocolRulesGridHost, 0, 1);
            this.protocolConfigLayout.Controls.Add(this.protocolFrameOptionsBar, 0, 2);
            this.protocolConfigLayout.Controls.Add(this.protocolRuleButtonsFlow, 0, 3);
            this.protocolConfigLayout.Controls.Add(this.protocolFieldsHeaderLabel, 0, 4);
            this.protocolConfigLayout.Controls.Add(this.protocolFieldsGridHost, 0, 5);
            this.protocolConfigLayout.Controls.Add(this.protocolFieldButtonsFlow, 0, 6);
            this.protocolConfigLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolConfigLayout.Location = new System.Drawing.Point(4, 4);
            this.protocolConfigLayout.Name = "protocolConfigLayout";
            this.protocolConfigLayout.RowCount = 7;
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.protocolConfigLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.protocolConfigLayout.Size = new System.Drawing.Size(348, 552);
            this.protocolConfigLayout.TabIndex = 0;
            // 
            // protocolRulesHeaderLabel
            // 
            this.protocolRulesHeaderLabel.AutoSize = true;
            this.protocolRulesHeaderLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.protocolRulesHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.protocolRulesHeaderLabel.Location = new System.Drawing.Point(2, 2);
            this.protocolRulesHeaderLabel.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.protocolRulesHeaderLabel.Name = "protocolRulesHeaderLabel";
            this.protocolRulesHeaderLabel.Size = new System.Drawing.Size(249, 19);
            this.protocolRulesHeaderLabel.TabIndex = 0;
            this.protocolRulesHeaderLabel.Text = "协议帧规则（选中行编辑下方字段）";
            // 
            // protocolRulesGridHost
            // 
            this.protocolRulesGridHost.BackColor = System.Drawing.Color.White;
            this.protocolRulesGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.protocolRulesGridHost.Controls.Add(this.protocolRulesGrid);
            this.protocolRulesGridHost.CornerRadius = 6;
            this.protocolRulesGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolRulesGridHost.FillColor = System.Drawing.Color.White;
            this.protocolRulesGridHost.Location = new System.Drawing.Point(0, 24);
            this.protocolRulesGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.protocolRulesGridHost.Name = "protocolRulesGridHost";
            this.protocolRulesGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.protocolRulesGridHost.Size = new System.Drawing.Size(348, 151);
            this.protocolRulesGridHost.TabIndex = 1;
            // 
            // protocolRulesGrid
            // 
            this.protocolRulesGrid.AllowUserToAddRows = false;
            this.protocolRulesGrid.AllowUserToDeleteRows = false;
            this.protocolRulesGrid.AllowUserToResizeRows = false;
            this.protocolRulesGrid.BackgroundColor = System.Drawing.Color.White;
            this.protocolRulesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.protocolRulesGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.protocolRulesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.protocolRulesGrid.ColumnHeadersHeight = 28;
            this.protocolRulesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.protocolRuleEnabledColumn,
            this.protocolRuleNameColumn,
            this.protocolRuleDirColumn,
            this.protocolRulePatternColumn,
            this.protocolRuleLenColumn,
            this.protocolRuleChecksumColumn});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.protocolRulesGrid.DefaultCellStyle = dataGridViewCellStyle10;
            this.protocolRulesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolRulesGrid.EnableHeadersVisualStyles = false;
            this.protocolRulesGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.protocolRulesGrid.Location = new System.Drawing.Point(3, 3);
            this.protocolRulesGrid.MultiSelect = false;
            this.protocolRulesGrid.Name = "protocolRulesGrid";
            this.protocolRulesGrid.RowHeadersVisible = false;
            this.protocolRulesGrid.RowHeadersWidth = 51;
            this.protocolRulesGrid.RowTemplate.Height = 26;
            this.protocolRulesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.protocolRulesGrid.Size = new System.Drawing.Size(342, 145);
            this.protocolRulesGrid.TabIndex = 0;
            this.protocolRulesGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProtocolRulesGrid_CellValueChanged);
            this.protocolRulesGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.ProtocolRulesGrid_CurrentCellDirtyStateChanged);
            this.protocolRulesGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.ProtocolGrid_DataError);
            this.protocolRulesGrid.SelectionChanged += new System.EventHandler(this.ProtocolRulesGrid_SelectionChanged);
            // 
            // protocolRuleEnabledColumn
            // 
            this.protocolRuleEnabledColumn.HeaderText = "启用";
            this.protocolRuleEnabledColumn.MinimumWidth = 6;
            this.protocolRuleEnabledColumn.Name = "protocolRuleEnabledColumn";
            this.protocolRuleEnabledColumn.Width = 44;
            // 
            // protocolRuleNameColumn
            // 
            this.protocolRuleNameColumn.HeaderText = "协议名";
            this.protocolRuleNameColumn.MinimumWidth = 6;
            this.protocolRuleNameColumn.Name = "protocolRuleNameColumn";
            this.protocolRuleNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolRuleNameColumn.Width = 66;
            // 
            // protocolRuleDirColumn
            // 
            this.protocolRuleDirColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.protocolRuleDirColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.protocolRuleDirColumn.HeaderText = "方向";
            this.protocolRuleDirColumn.Items.AddRange(new object[] {
            "ALL",
            "RX",
            "TX"});
            this.protocolRuleDirColumn.MinimumWidth = 6;
            this.protocolRuleDirColumn.Name = "protocolRuleDirColumn";
            this.protocolRuleDirColumn.Width = 54;
            // 
            // protocolRulePatternColumn
            // 
            this.protocolRulePatternColumn.HeaderText = "特征HEX";
            this.protocolRulePatternColumn.MinimumWidth = 6;
            this.protocolRulePatternColumn.Name = "protocolRulePatternColumn";
            this.protocolRulePatternColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolRulePatternColumn.Width = 86;
            // 
            // protocolRuleLenColumn
            // 
            this.protocolRuleLenColumn.HeaderText = "帧长";
            this.protocolRuleLenColumn.MinimumWidth = 6;
            this.protocolRuleLenColumn.Name = "protocolRuleLenColumn";
            this.protocolRuleLenColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolRuleLenColumn.Width = 44;
            // 
            // protocolRuleChecksumColumn
            // 
            this.protocolRuleChecksumColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.protocolRuleChecksumColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.protocolRuleChecksumColumn.HeaderText = "校验";
            this.protocolRuleChecksumColumn.Items.AddRange(new object[] {
            "无",
            "CRC16低",
            "CRC16高",
            "CCITT",
            "XOR8",
            "SUM8",
            "LRC",
            "CRC32"});
            this.protocolRuleChecksumColumn.MinimumWidth = 6;
            this.protocolRuleChecksumColumn.Name = "protocolRuleChecksumColumn";
            this.protocolRuleChecksumColumn.Width = 76;
            // 
            // protocolFrameOptionsBar
            // 
            this.protocolFrameOptionsBar.Controls.Add(this.protocolLenOffLabel);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolLenOffInput);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolLenExtraLabel);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolLenExtraInput);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolCrcStartLabel);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolCrcStartInput);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolTailLabel);
            this.protocolFrameOptionsBar.Controls.Add(this.protocolTailInput);
            this.protocolFrameOptionsBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolFrameOptionsBar.Location = new System.Drawing.Point(0, 177);
            this.protocolFrameOptionsBar.Margin = new System.Windows.Forms.Padding(0);
            this.protocolFrameOptionsBar.Name = "protocolFrameOptionsBar";
            this.protocolFrameOptionsBar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.protocolFrameOptionsBar.Size = new System.Drawing.Size(348, 34);
            this.protocolFrameOptionsBar.TabIndex = 2;
            this.protocolFrameOptionsBar.WrapContents = false;
            // 
            // protocolLenOffLabel
            // 
            this.protocolLenOffLabel.AutoSize = true;
            this.protocolLenOffLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.protocolLenOffLabel.Location = new System.Drawing.Point(0, 8);
            this.protocolLenOffLabel.Margin = new System.Windows.Forms.Padding(0, 4, 2, 0);
            this.protocolLenOffLabel.Name = "protocolLenOffLabel";
            this.protocolLenOffLabel.Size = new System.Drawing.Size(39, 20);
            this.protocolLenOffLabel.TabIndex = 0;
            this.protocolLenOffLabel.Text = "长偏";
            // 
            // protocolLenOffInput
            // 
            this.protocolLenOffInput.Location = new System.Drawing.Point(41, 5);
            this.protocolLenOffInput.Margin = new System.Windows.Forms.Padding(0, 1, 6, 0);
            this.protocolLenOffInput.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.protocolLenOffInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.protocolLenOffInput.Name = "protocolLenOffInput";
            this.protocolLenOffInput.Size = new System.Drawing.Size(44, 27);
            this.protocolLenOffInput.TabIndex = 1;
            this.protocolLenOffInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.protocolLenOffInput.ValueChanged += new System.EventHandler(this.ProtocolFrameOptions_Changed);
            // 
            // protocolLenExtraLabel
            // 
            this.protocolLenExtraLabel.AutoSize = true;
            this.protocolLenExtraLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.protocolLenExtraLabel.Location = new System.Drawing.Point(91, 8);
            this.protocolLenExtraLabel.Margin = new System.Windows.Forms.Padding(0, 4, 2, 0);
            this.protocolLenExtraLabel.Name = "protocolLenExtraLabel";
            this.protocolLenExtraLabel.Size = new System.Drawing.Size(39, 20);
            this.protocolLenExtraLabel.TabIndex = 2;
            this.protocolLenExtraLabel.Text = "附加";
            // 
            // protocolLenExtraInput
            // 
            this.protocolLenExtraInput.Location = new System.Drawing.Point(132, 5);
            this.protocolLenExtraInput.Margin = new System.Windows.Forms.Padding(0, 1, 6, 0);
            this.protocolLenExtraInput.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.protocolLenExtraInput.Name = "protocolLenExtraInput";
            this.protocolLenExtraInput.Size = new System.Drawing.Size(42, 27);
            this.protocolLenExtraInput.TabIndex = 3;
            this.protocolLenExtraInput.ValueChanged += new System.EventHandler(this.ProtocolFrameOptions_Changed);
            // 
            // protocolCrcStartLabel
            // 
            this.protocolCrcStartLabel.AutoSize = true;
            this.protocolCrcStartLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.protocolCrcStartLabel.Location = new System.Drawing.Point(180, 8);
            this.protocolCrcStartLabel.Margin = new System.Windows.Forms.Padding(0, 4, 2, 0);
            this.protocolCrcStartLabel.Name = "protocolCrcStartLabel";
            this.protocolCrcStartLabel.Size = new System.Drawing.Size(39, 20);
            this.protocolCrcStartLabel.TabIndex = 4;
            this.protocolCrcStartLabel.Text = "校起";
            // 
            // protocolCrcStartInput
            // 
            this.protocolCrcStartInput.Location = new System.Drawing.Point(221, 5);
            this.protocolCrcStartInput.Margin = new System.Windows.Forms.Padding(0, 1, 6, 0);
            this.protocolCrcStartInput.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.protocolCrcStartInput.Name = "protocolCrcStartInput";
            this.protocolCrcStartInput.Size = new System.Drawing.Size(42, 27);
            this.protocolCrcStartInput.TabIndex = 5;
            this.protocolCrcStartInput.ValueChanged += new System.EventHandler(this.ProtocolFrameOptions_Changed);
            // 
            // protocolTailLabel
            // 
            this.protocolTailLabel.AutoSize = true;
            this.protocolTailLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.protocolTailLabel.Location = new System.Drawing.Point(269, 8);
            this.protocolTailLabel.Margin = new System.Windows.Forms.Padding(0, 4, 2, 0);
            this.protocolTailLabel.Name = "protocolTailLabel";
            this.protocolTailLabel.Size = new System.Drawing.Size(39, 20);
            this.protocolTailLabel.TabIndex = 6;
            this.protocolTailLabel.Text = "帧尾";
            // 
            // protocolTailInput
            // 
            this.protocolTailInput.Location = new System.Drawing.Point(310, 5);
            this.protocolTailInput.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.protocolTailInput.Name = "protocolTailInput";
            this.protocolTailInput.Size = new System.Drawing.Size(44, 27);
            this.protocolTailInput.TabIndex = 7;
            this.protocolTailInput.TextChanged += new System.EventHandler(this.ProtocolFrameOptions_Changed);
            // 
            // protocolRuleButtonsFlow
            // 
            this.protocolRuleButtonsFlow.Controls.Add(this.addProtocolRuleButton);
            this.protocolRuleButtonsFlow.Controls.Add(this.removeProtocolRuleButton);
            this.protocolRuleButtonsFlow.Controls.Add(this.exportProtocolTemplateButton);
            this.protocolRuleButtonsFlow.Controls.Add(this.aiImportProtocolButton);
            this.protocolRuleButtonsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolRuleButtonsFlow.Location = new System.Drawing.Point(0, 211);
            this.protocolRuleButtonsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.protocolRuleButtonsFlow.Name = "protocolRuleButtonsFlow";
            this.protocolRuleButtonsFlow.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.protocolRuleButtonsFlow.Size = new System.Drawing.Size(348, 32);
            this.protocolRuleButtonsFlow.TabIndex = 3;
            this.protocolRuleButtonsFlow.WrapContents = false;
            // 
            // addProtocolRuleButton
            // 
            this.addProtocolRuleButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addProtocolRuleButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addProtocolRuleButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addProtocolRuleButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.addProtocolRuleButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.addProtocolRuleButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.addProtocolRuleButton.Location = new System.Drawing.Point(0, 2);
            this.addProtocolRuleButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.addProtocolRuleButton.Name = "addProtocolRuleButton";
            this.addProtocolRuleButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addProtocolRuleButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addProtocolRuleButton.Size = new System.Drawing.Size(64, 26);
            this.addProtocolRuleButton.TabIndex = 0;
            this.addProtocolRuleButton.Text = "+ 协议";
            this.addProtocolRuleButton.Click += new System.EventHandler(this.AddProtocolRuleButton_Click);
            // 
            // removeProtocolRuleButton
            // 
            this.removeProtocolRuleButton.BackColor = System.Drawing.Color.White;
            this.removeProtocolRuleButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.removeProtocolRuleButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removeProtocolRuleButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.removeProtocolRuleButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.removeProtocolRuleButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.removeProtocolRuleButton.Location = new System.Drawing.Point(70, 2);
            this.removeProtocolRuleButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.removeProtocolRuleButton.Name = "removeProtocolRuleButton";
            this.removeProtocolRuleButton.NormalBackColor = System.Drawing.Color.White;
            this.removeProtocolRuleButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.removeProtocolRuleButton.Size = new System.Drawing.Size(52, 26);
            this.removeProtocolRuleButton.TabIndex = 1;
            this.removeProtocolRuleButton.Text = "删除";
            this.removeProtocolRuleButton.Click += new System.EventHandler(this.RemoveProtocolRuleButton_Click);
            // 
            // exportProtocolTemplateButton
            // 
            this.exportProtocolTemplateButton.BackColor = System.Drawing.Color.White;
            this.exportProtocolTemplateButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.exportProtocolTemplateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exportProtocolTemplateButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.exportProtocolTemplateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.exportProtocolTemplateButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.exportProtocolTemplateButton.Location = new System.Drawing.Point(128, 2);
            this.exportProtocolTemplateButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.exportProtocolTemplateButton.Name = "exportProtocolTemplateButton";
            this.exportProtocolTemplateButton.NormalBackColor = System.Drawing.Color.White;
            this.exportProtocolTemplateButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.exportProtocolTemplateButton.Size = new System.Drawing.Size(74, 26);
            this.exportProtocolTemplateButton.TabIndex = 2;
            this.exportProtocolTemplateButton.Text = "下载模板";
            this.exportProtocolTemplateButton.Click += new System.EventHandler(this.ExportProtocolTemplateButton_Click);
            // 
            // aiImportProtocolButton
            // 
            this.aiImportProtocolButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.aiImportProtocolButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(210)))), ((int)(((byte)(254)))));
            this.aiImportProtocolButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.aiImportProtocolButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.aiImportProtocolButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.aiImportProtocolButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            this.aiImportProtocolButton.Location = new System.Drawing.Point(208, 2);
            this.aiImportProtocolButton.Margin = new System.Windows.Forms.Padding(0);
            this.aiImportProtocolButton.Name = "aiImportProtocolButton";
            this.aiImportProtocolButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.aiImportProtocolButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(210)))), ((int)(((byte)(254)))));
            this.aiImportProtocolButton.Size = new System.Drawing.Size(92, 26);
            this.aiImportProtocolButton.TabIndex = 3;
            this.aiImportProtocolButton.Text = "AI 智能导入";
            this.aiImportProtocolButton.Click += new System.EventHandler(this.AiImportProtocolButton_Click);
            // 
            // protocolFieldsHeaderLabel
            // 
            this.protocolFieldsHeaderLabel.AutoSize = true;
            this.protocolFieldsHeaderLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.protocolFieldsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.protocolFieldsHeaderLabel.Location = new System.Drawing.Point(2, 245);
            this.protocolFieldsHeaderLabel.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.protocolFieldsHeaderLabel.Name = "protocolFieldsHeaderLabel";
            this.protocolFieldsHeaderLabel.Size = new System.Drawing.Size(329, 19);
            this.protocolFieldsHeaderLabel.TabIndex = 4;
            this.protocolFieldsHeaderLabel.Text = "字段定义（偏移/长度/类型/字节序/系数/枚举）";
            // 
            // protocolFieldsGridHost
            // 
            this.protocolFieldsGridHost.BackColor = System.Drawing.Color.White;
            this.protocolFieldsGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.protocolFieldsGridHost.Controls.Add(this.protocolFieldsGrid);
            this.protocolFieldsGridHost.CornerRadius = 6;
            this.protocolFieldsGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolFieldsGridHost.FillColor = System.Drawing.Color.White;
            this.protocolFieldsGridHost.Location = new System.Drawing.Point(0, 267);
            this.protocolFieldsGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.protocolFieldsGridHost.Name = "protocolFieldsGridHost";
            this.protocolFieldsGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.protocolFieldsGridHost.Size = new System.Drawing.Size(348, 250);
            this.protocolFieldsGridHost.TabIndex = 5;
            // 
            // protocolFieldsGrid
            // 
            this.protocolFieldsGrid.AllowUserToAddRows = false;
            this.protocolFieldsGrid.AllowUserToDeleteRows = false;
            this.protocolFieldsGrid.AllowUserToResizeRows = false;
            this.protocolFieldsGrid.BackgroundColor = System.Drawing.Color.White;
            this.protocolFieldsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.protocolFieldsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle11.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.protocolFieldsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.protocolFieldsGrid.ColumnHeadersHeight = 28;
            this.protocolFieldsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.protocolFieldNameColumn,
            this.protocolFieldOffsetColumn,
            this.protocolFieldLenColumn,
            this.protocolFieldTypeColumn,
            this.protocolFieldEndianColumn,
            this.protocolFieldBitColumn,
            this.protocolFieldScaleColumn,
            this.protocolFieldValOffsetColumn,
            this.protocolFieldUnitColumn,
            this.protocolFieldEnumColumn});
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.protocolFieldsGrid.DefaultCellStyle = dataGridViewCellStyle12;
            this.protocolFieldsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolFieldsGrid.EnableHeadersVisualStyles = false;
            this.protocolFieldsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.protocolFieldsGrid.Location = new System.Drawing.Point(3, 3);
            this.protocolFieldsGrid.MultiSelect = false;
            this.protocolFieldsGrid.Name = "protocolFieldsGrid";
            this.protocolFieldsGrid.RowHeadersVisible = false;
            this.protocolFieldsGrid.RowHeadersWidth = 51;
            this.protocolFieldsGrid.RowTemplate.Height = 26;
            this.protocolFieldsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.protocolFieldsGrid.Size = new System.Drawing.Size(342, 244);
            this.protocolFieldsGrid.TabIndex = 0;
            this.protocolFieldsGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProtocolFieldsGrid_CellValueChanged);
            this.protocolFieldsGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.ProtocolFieldsGrid_CurrentCellDirtyStateChanged);
            this.protocolFieldsGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.ProtocolGrid_DataError);
            // 
            // protocolFieldNameColumn
            // 
            this.protocolFieldNameColumn.HeaderText = "字段名";
            this.protocolFieldNameColumn.MinimumWidth = 6;
            this.protocolFieldNameColumn.Name = "protocolFieldNameColumn";
            this.protocolFieldNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldNameColumn.Width = 64;
            // 
            // protocolFieldOffsetColumn
            // 
            this.protocolFieldOffsetColumn.HeaderText = "偏移";
            this.protocolFieldOffsetColumn.MinimumWidth = 6;
            this.protocolFieldOffsetColumn.Name = "protocolFieldOffsetColumn";
            this.protocolFieldOffsetColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldOffsetColumn.Width = 42;
            // 
            // protocolFieldLenColumn
            // 
            this.protocolFieldLenColumn.HeaderText = "长度";
            this.protocolFieldLenColumn.MinimumWidth = 6;
            this.protocolFieldLenColumn.Name = "protocolFieldLenColumn";
            this.protocolFieldLenColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldLenColumn.Width = 42;
            // 
            // protocolFieldTypeColumn
            // 
            this.protocolFieldTypeColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.protocolFieldTypeColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.protocolFieldTypeColumn.HeaderText = "类型";
            this.protocolFieldTypeColumn.Items.AddRange(new object[] {
            "uint8",
            "int8",
            "uint16",
            "int16",
            "uint32",
            "int32",
            "float32",
            "hex",
            "ascii",
            "bit"});
            this.protocolFieldTypeColumn.MinimumWidth = 6;
            this.protocolFieldTypeColumn.Name = "protocolFieldTypeColumn";
            this.protocolFieldTypeColumn.Width = 64;
            // 
            // protocolFieldEndianColumn
            // 
            this.protocolFieldEndianColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.protocolFieldEndianColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.protocolFieldEndianColumn.HeaderText = "序";
            this.protocolFieldEndianColumn.Items.AddRange(new object[] {
            "BE",
            "LE"});
            this.protocolFieldEndianColumn.MinimumWidth = 6;
            this.protocolFieldEndianColumn.Name = "protocolFieldEndianColumn";
            this.protocolFieldEndianColumn.Width = 46;
            // 
            // protocolFieldBitColumn
            // 
            this.protocolFieldBitColumn.HeaderText = "位域";
            this.protocolFieldBitColumn.MinimumWidth = 6;
            this.protocolFieldBitColumn.Name = "protocolFieldBitColumn";
            this.protocolFieldBitColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldBitColumn.Width = 42;
            // 
            // protocolFieldScaleColumn
            // 
            this.protocolFieldScaleColumn.HeaderText = "系数";
            this.protocolFieldScaleColumn.MinimumWidth = 6;
            this.protocolFieldScaleColumn.Name = "protocolFieldScaleColumn";
            this.protocolFieldScaleColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldScaleColumn.Width = 44;
            // 
            // protocolFieldValOffsetColumn
            // 
            this.protocolFieldValOffsetColumn.HeaderText = "偏置";
            this.protocolFieldValOffsetColumn.MinimumWidth = 6;
            this.protocolFieldValOffsetColumn.Name = "protocolFieldValOffsetColumn";
            this.protocolFieldValOffsetColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldValOffsetColumn.Width = 44;
            // 
            // protocolFieldUnitColumn
            // 
            this.protocolFieldUnitColumn.HeaderText = "单位";
            this.protocolFieldUnitColumn.MinimumWidth = 6;
            this.protocolFieldUnitColumn.Name = "protocolFieldUnitColumn";
            this.protocolFieldUnitColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldUnitColumn.Width = 42;
            // 
            // protocolFieldEnumColumn
            // 
            this.protocolFieldEnumColumn.HeaderText = "枚举映射";
            this.protocolFieldEnumColumn.MinimumWidth = 6;
            this.protocolFieldEnumColumn.Name = "protocolFieldEnumColumn";
            this.protocolFieldEnumColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolFieldEnumColumn.Width = 112;
            // 
            // protocolFieldButtonsFlow
            // 
            this.protocolFieldButtonsFlow.Controls.Add(this.addProtocolFieldButton);
            this.protocolFieldButtonsFlow.Controls.Add(this.removeProtocolFieldButton);
            this.protocolFieldButtonsFlow.Controls.Add(this.moveUpProtocolFieldButton);
            this.protocolFieldButtonsFlow.Controls.Add(this.moveDownProtocolFieldButton);
            this.protocolFieldButtonsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolFieldButtonsFlow.Location = new System.Drawing.Point(0, 519);
            this.protocolFieldButtonsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.protocolFieldButtonsFlow.Name = "protocolFieldButtonsFlow";
            this.protocolFieldButtonsFlow.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.protocolFieldButtonsFlow.Size = new System.Drawing.Size(348, 33);
            this.protocolFieldButtonsFlow.TabIndex = 6;
            this.protocolFieldButtonsFlow.WrapContents = false;
            // 
            // addProtocolFieldButton
            // 
            this.addProtocolFieldButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addProtocolFieldButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addProtocolFieldButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addProtocolFieldButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.addProtocolFieldButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.addProtocolFieldButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.addProtocolFieldButton.Location = new System.Drawing.Point(0, 2);
            this.addProtocolFieldButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.addProtocolFieldButton.Name = "addProtocolFieldButton";
            this.addProtocolFieldButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.addProtocolFieldButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.addProtocolFieldButton.Size = new System.Drawing.Size(64, 26);
            this.addProtocolFieldButton.TabIndex = 0;
            this.addProtocolFieldButton.Text = "+ 字段";
            this.addProtocolFieldButton.Click += new System.EventHandler(this.AddProtocolFieldButton_Click);
            // 
            // removeProtocolFieldButton
            // 
            this.removeProtocolFieldButton.BackColor = System.Drawing.Color.White;
            this.removeProtocolFieldButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.removeProtocolFieldButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removeProtocolFieldButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.removeProtocolFieldButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.removeProtocolFieldButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.removeProtocolFieldButton.Location = new System.Drawing.Point(70, 2);
            this.removeProtocolFieldButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.removeProtocolFieldButton.Name = "removeProtocolFieldButton";
            this.removeProtocolFieldButton.NormalBackColor = System.Drawing.Color.White;
            this.removeProtocolFieldButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.removeProtocolFieldButton.Size = new System.Drawing.Size(72, 26);
            this.removeProtocolFieldButton.TabIndex = 1;
            this.removeProtocolFieldButton.Text = "删除字段";
            this.removeProtocolFieldButton.Click += new System.EventHandler(this.RemoveProtocolFieldButton_Click);
            // 
            // moveUpProtocolFieldButton
            // 
            this.moveUpProtocolFieldButton.BackColor = System.Drawing.Color.White;
            this.moveUpProtocolFieldButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.moveUpProtocolFieldButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.moveUpProtocolFieldButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.moveUpProtocolFieldButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.moveUpProtocolFieldButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.moveUpProtocolFieldButton.Location = new System.Drawing.Point(148, 2);
            this.moveUpProtocolFieldButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.moveUpProtocolFieldButton.Name = "moveUpProtocolFieldButton";
            this.moveUpProtocolFieldButton.NormalBackColor = System.Drawing.Color.White;
            this.moveUpProtocolFieldButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.moveUpProtocolFieldButton.Size = new System.Drawing.Size(46, 26);
            this.moveUpProtocolFieldButton.TabIndex = 2;
            this.moveUpProtocolFieldButton.Text = "上移";
            this.moveUpProtocolFieldButton.Click += new System.EventHandler(this.MoveUpProtocolFieldButton_Click);
            // 
            // moveDownProtocolFieldButton
            // 
            this.moveDownProtocolFieldButton.BackColor = System.Drawing.Color.White;
            this.moveDownProtocolFieldButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.moveDownProtocolFieldButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.moveDownProtocolFieldButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.moveDownProtocolFieldButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.moveDownProtocolFieldButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.moveDownProtocolFieldButton.Location = new System.Drawing.Point(200, 2);
            this.moveDownProtocolFieldButton.Margin = new System.Windows.Forms.Padding(0);
            this.moveDownProtocolFieldButton.Name = "moveDownProtocolFieldButton";
            this.moveDownProtocolFieldButton.NormalBackColor = System.Drawing.Color.White;
            this.moveDownProtocolFieldButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.moveDownProtocolFieldButton.Size = new System.Drawing.Size(46, 26);
            this.moveDownProtocolFieldButton.TabIndex = 3;
            this.moveDownProtocolFieldButton.Text = "下移";
            this.moveDownProtocolFieldButton.Click += new System.EventHandler(this.MoveDownProtocolFieldButton_Click);
            // 
            // protocolLogSubTab
            // 
            this.protocolLogSubTab.BackColor = System.Drawing.Color.White;
            this.protocolLogSubTab.Controls.Add(this.protocolLogLayout);
            this.protocolLogSubTab.Location = new System.Drawing.Point(4, 25);
            this.protocolLogSubTab.Name = "protocolLogSubTab";
            this.protocolLogSubTab.Padding = new System.Windows.Forms.Padding(4);
            this.protocolLogSubTab.Size = new System.Drawing.Size(350, 564);
            this.protocolLogSubTab.TabIndex = 1;
            this.protocolLogSubTab.Text = "实时译文";
            // 
            // protocolLogLayout
            // 
            this.protocolLogLayout.ColumnCount = 1;
            this.protocolLogLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLogLayout.Controls.Add(this.protocolLogTopBar, 0, 0);
            this.protocolLogLayout.Controls.Add(this.protocolLogGridHost, 0, 1);
            this.protocolLogLayout.Controls.Add(this.protocolLogDetailHost, 0, 2);
            this.protocolLogLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLogLayout.Location = new System.Drawing.Point(4, 4);
            this.protocolLogLayout.Name = "protocolLogLayout";
            this.protocolLogLayout.RowCount = 3;
            this.protocolLogLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.protocolLogLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLogLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.protocolLogLayout.Size = new System.Drawing.Size(342, 556);
            this.protocolLogLayout.TabIndex = 0;
            // 
            // protocolLogTopBar
            // 
            this.protocolLogTopBar.Controls.Add(this.clearProtocolLogButton);
            this.protocolLogTopBar.Controls.Add(this.exportProtocolLogButton);
            this.protocolLogTopBar.Controls.Add(this.protocolLogCountLabel);
            this.protocolLogTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLogTopBar.Location = new System.Drawing.Point(0, 0);
            this.protocolLogTopBar.Margin = new System.Windows.Forms.Padding(0);
            this.protocolLogTopBar.Name = "protocolLogTopBar";
            this.protocolLogTopBar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.protocolLogTopBar.Size = new System.Drawing.Size(342, 32);
            this.protocolLogTopBar.TabIndex = 0;
            this.protocolLogTopBar.WrapContents = false;
            // 
            // clearProtocolLogButton
            // 
            this.clearProtocolLogButton.BackColor = System.Drawing.Color.White;
            this.clearProtocolLogButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.clearProtocolLogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearProtocolLogButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.clearProtocolLogButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.clearProtocolLogButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.clearProtocolLogButton.Location = new System.Drawing.Point(0, 2);
            this.clearProtocolLogButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.clearProtocolLogButton.Name = "clearProtocolLogButton";
            this.clearProtocolLogButton.NormalBackColor = System.Drawing.Color.White;
            this.clearProtocolLogButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.clearProtocolLogButton.Size = new System.Drawing.Size(52, 26);
            this.clearProtocolLogButton.TabIndex = 0;
            this.clearProtocolLogButton.Text = "清空";
            this.clearProtocolLogButton.Click += new System.EventHandler(this.ClearProtocolLogButton_Click);
            // 
            // exportProtocolLogButton
            // 
            this.exportProtocolLogButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.exportProtocolLogButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.exportProtocolLogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exportProtocolLogButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.exportProtocolLogButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.exportProtocolLogButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.exportProtocolLogButton.Location = new System.Drawing.Point(58, 2);
            this.exportProtocolLogButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.exportProtocolLogButton.Name = "exportProtocolLogButton";
            this.exportProtocolLogButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.exportProtocolLogButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.exportProtocolLogButton.Size = new System.Drawing.Size(74, 26);
            this.exportProtocolLogButton.TabIndex = 1;
            this.exportProtocolLogButton.Text = "导出CSV";
            this.exportProtocolLogButton.Click += new System.EventHandler(this.ExportProtocolLogButton_Click);
            // 
            // protocolLogCountLabel
            // 
            this.protocolLogCountLabel.AutoSize = true;
            this.protocolLogCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.protocolLogCountLabel.Location = new System.Drawing.Point(142, 7);
            this.protocolLogCountLabel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.protocolLogCountLabel.Name = "protocolLogCountLabel";
            this.protocolLogCountLabel.Size = new System.Drawing.Size(86, 20);
            this.protocolLogCountLabel.TabIndex = 2;
            this.protocolLogCountLabel.Text = "已解析 0 帧";
            // 
            // protocolLogGridHost
            // 
            this.protocolLogGridHost.BackColor = System.Drawing.Color.White;
            this.protocolLogGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.protocolLogGridHost.Controls.Add(this.protocolLogGrid);
            this.protocolLogGridHost.CornerRadius = 6;
            this.protocolLogGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLogGridHost.FillColor = System.Drawing.Color.White;
            this.protocolLogGridHost.Location = new System.Drawing.Point(0, 34);
            this.protocolLogGridHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.protocolLogGridHost.Name = "protocolLogGridHost";
            this.protocolLogGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.protocolLogGridHost.Size = new System.Drawing.Size(342, 412);
            this.protocolLogGridHost.TabIndex = 1;
            // 
            // protocolLogGrid
            // 
            this.protocolLogGrid.AllowUserToAddRows = false;
            this.protocolLogGrid.AllowUserToDeleteRows = false;
            this.protocolLogGrid.AllowUserToResizeRows = false;
            this.protocolLogGrid.BackgroundColor = System.Drawing.Color.White;
            this.protocolLogGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.protocolLogGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle13.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.protocolLogGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.protocolLogGrid.ColumnHeadersHeight = 28;
            this.protocolLogGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.protocolLogTimeColumn,
            this.protocolLogDirColumn,
            this.protocolLogRuleColumn,
            this.protocolLogCrcColumn,
            this.protocolLogSummaryColumn});
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.protocolLogGrid.DefaultCellStyle = dataGridViewCellStyle14;
            this.protocolLogGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLogGrid.EnableHeadersVisualStyles = false;
            this.protocolLogGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.protocolLogGrid.Location = new System.Drawing.Point(3, 3);
            this.protocolLogGrid.MultiSelect = false;
            this.protocolLogGrid.Name = "protocolLogGrid";
            this.protocolLogGrid.ReadOnly = true;
            this.protocolLogGrid.RowHeadersVisible = false;
            this.protocolLogGrid.RowHeadersWidth = 51;
            this.protocolLogGrid.RowTemplate.Height = 24;
            this.protocolLogGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.protocolLogGrid.Size = new System.Drawing.Size(336, 406);
            this.protocolLogGrid.TabIndex = 0;
            this.protocolLogGrid.SelectionChanged += new System.EventHandler(this.ProtocolLogGrid_SelectionChanged);
            // 
            // protocolLogTimeColumn
            // 
            this.protocolLogTimeColumn.HeaderText = "时间";
            this.protocolLogTimeColumn.MinimumWidth = 6;
            this.protocolLogTimeColumn.Name = "protocolLogTimeColumn";
            this.protocolLogTimeColumn.ReadOnly = true;
            this.protocolLogTimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolLogTimeColumn.Width = 86;
            // 
            // protocolLogDirColumn
            // 
            this.protocolLogDirColumn.HeaderText = "方向";
            this.protocolLogDirColumn.MinimumWidth = 6;
            this.protocolLogDirColumn.Name = "protocolLogDirColumn";
            this.protocolLogDirColumn.ReadOnly = true;
            this.protocolLogDirColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolLogDirColumn.Width = 44;
            // 
            // protocolLogRuleColumn
            // 
            this.protocolLogRuleColumn.HeaderText = "协议";
            this.protocolLogRuleColumn.MinimumWidth = 6;
            this.protocolLogRuleColumn.Name = "protocolLogRuleColumn";
            this.protocolLogRuleColumn.ReadOnly = true;
            this.protocolLogRuleColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolLogRuleColumn.Width = 62;
            // 
            // protocolLogCrcColumn
            // 
            this.protocolLogCrcColumn.HeaderText = "校验";
            this.protocolLogCrcColumn.MinimumWidth = 6;
            this.protocolLogCrcColumn.Name = "protocolLogCrcColumn";
            this.protocolLogCrcColumn.ReadOnly = true;
            this.protocolLogCrcColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.protocolLogCrcColumn.Width = 44;
            // 
            // protocolLogSummaryColumn
            // 
            this.protocolLogSummaryColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.protocolLogSummaryColumn.HeaderText = "翻译结果";
            this.protocolLogSummaryColumn.MinimumWidth = 6;
            this.protocolLogSummaryColumn.Name = "protocolLogSummaryColumn";
            this.protocolLogSummaryColumn.ReadOnly = true;
            this.protocolLogSummaryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // protocolLogDetailHost
            // 
            this.protocolLogDetailHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.protocolLogDetailHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.protocolLogDetailHost.Controls.Add(this.protocolLogDetailBox);
            this.protocolLogDetailHost.CornerRadius = 6;
            this.protocolLogDetailHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLogDetailHost.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.protocolLogDetailHost.Location = new System.Drawing.Point(0, 450);
            this.protocolLogDetailHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.protocolLogDetailHost.Name = "protocolLogDetailHost";
            this.protocolLogDetailHost.Padding = new System.Windows.Forms.Padding(6);
            this.protocolLogDetailHost.Size = new System.Drawing.Size(342, 104);
            this.protocolLogDetailHost.TabIndex = 2;
            // 
            // protocolLogDetailBox
            // 
            this.protocolLogDetailBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.protocolLogDetailBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.protocolLogDetailBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLogDetailBox.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.protocolLogDetailBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.protocolLogDetailBox.Location = new System.Drawing.Point(6, 6);
            this.protocolLogDetailBox.Multiline = true;
            this.protocolLogDetailBox.Name = "protocolLogDetailBox";
            this.protocolLogDetailBox.ReadOnly = true;
            this.protocolLogDetailBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.protocolLogDetailBox.Size = new System.Drawing.Size(330, 92);
            this.protocolLogDetailBox.TabIndex = 0;
            // 
            // statusPanel
            // 
            this.statusPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.statusPanel.Controls.Add(this.readyLabel);
            this.statusPanel.Controls.Add(this.statusRightFlow);
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Location = new System.Drawing.Point(14, 746);
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(1232, 28);
            this.statusPanel.TabIndex = 2;
            // 
            // readyLabel
            // 
            this.readyLabel.AutoEllipsis = true;
            this.readyLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.readyLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.readyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.readyLabel.Location = new System.Drawing.Point(0, 0);
            this.readyLabel.Name = "readyLabel";
            this.readyLabel.Padding = new System.Windows.Forms.Padding(2, 0, 12, 0);
            this.readyLabel.Size = new System.Drawing.Size(1058, 28);
            this.readyLabel.TabIndex = 0;
            this.readyLabel.Text = "●  就绪";
            this.readyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusRightFlow
            // 
            this.statusRightFlow.AutoSize = true;
            this.statusRightFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.statusRightFlow.Controls.Add(this.resetCountersButton);
            this.statusRightFlow.Controls.Add(this.byteCountLabel);
            this.statusRightFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.statusRightFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.statusRightFlow.Location = new System.Drawing.Point(1058, 0);
            this.statusRightFlow.Name = "statusRightFlow";
            this.statusRightFlow.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.statusRightFlow.Size = new System.Drawing.Size(174, 28);
            this.statusRightFlow.TabIndex = 1;
            this.statusRightFlow.WrapContents = false;
            // 
            // resetCountersButton
            // 
            this.resetCountersButton.BackColor = System.Drawing.Color.White;
            this.resetCountersButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.resetCountersButton.CornerRadius = 5;
            this.resetCountersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.resetCountersButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.resetCountersButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.resetCountersButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.resetCountersButton.Location = new System.Drawing.Point(128, 3);
            this.resetCountersButton.Margin = new System.Windows.Forms.Padding(8, 1, 0, 0);
            this.resetCountersButton.Name = "resetCountersButton";
            this.resetCountersButton.NormalBackColor = System.Drawing.Color.White;
            this.resetCountersButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.resetCountersButton.Size = new System.Drawing.Size(46, 22);
            this.resetCountersButton.TabIndex = 0;
            this.resetCountersButton.Text = "归零";
            this.resetCountersButton.Click += new System.EventHandler(this.ResetCountersButton_Click);
            // 
            // byteCountLabel
            // 
            this.byteCountLabel.AutoSize = true;
            this.byteCountLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.byteCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.byteCountLabel.Location = new System.Drawing.Point(0, 6);
            this.byteCountLabel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.byteCountLabel.Name = "byteCountLabel";
            this.byteCountLabel.Size = new System.Drawing.Size(120, 20);
            this.byteCountLabel.TabIndex = 1;
            this.byteCountLabel.Text = "RX: 0 B   TX: 0 B";
            // 
            // uiFlushTimer
            // 
            this.uiFlushTimer.Interval = 30;
            this.uiFlushTimer.Tick += new System.EventHandler(this.UiFlushTimer_Tick);
            // 
            // periodicSendTimer
            // 
            this.periodicSendTimer.Interval = 1000;
            this.periodicSendTimer.Tick += new System.EventHandler(this.PeriodicSendTimer_Tick);
            // 
            // portDebounceTimer
            // 
            this.portDebounceTimer.Interval = 350;
            this.portDebounceTimer.Tick += new System.EventHandler(this.PortDebounceTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1260, 780);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1020, 660);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "串口调试助手";
            this.mainLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.workspaceSplit.Panel1.ResumeLayout(false);
            this.workspaceSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.workspaceSplit)).EndInit();
            this.workspaceSplit.ResumeLayout(false);
            this.connectionPanel.ResumeLayout(false);
            this.connectionFieldsScroll.ResumeLayout(false);
            this.connectionFieldsScroll.PerformLayout();
            this.connectionFieldsLayout.ResumeLayout(false);
            this.connectionFieldsLayout.PerformLayout();
            this.portRowLayout.ResumeLayout(false);
            this.baudParityRowLayout.ResumeLayout(false);
            this.baudParityRowLayout.PerformLayout();
            this.bitsRowLayout.ResumeLayout(false);
            this.bitsRowLayout.PerformLayout();
            this.flowRowPanel.ResumeLayout(false);
            this.flowRowPanel.PerformLayout();
            this.linesRowPanel.ResumeLayout(false);
            this.linesRowPanel.PerformLayout();
            this.connectionFooterPanel.ResumeLayout(false);
            this.connectionStatusBadge.ResumeLayout(false);
            this.connectionHeaderPanel.ResumeLayout(false);
            this.connectionHeaderPanel.PerformLayout();
            this.utilitySplit.Panel1.ResumeLayout(false);
            this.utilitySplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.utilitySplit)).EndInit();
            this.utilitySplit.ResumeLayout(false);
            this.consoleLayout.ResumeLayout(false);
            this.receivePanel.ResumeLayout(false);
            this.receiveBodyOuter.ResumeLayout(false);
            this.receiveBoxHost.ResumeLayout(false);
            this.receiveContextMenu.ResumeLayout(false);
            this.receiveHeaderLayout.ResumeLayout(false);
            this.receiveTitleBar.ResumeLayout(false);
            this.receiveTitleBar.PerformLayout();
            this.receiveActionsFlow.ResumeLayout(false);
            this.receiveToolbar.ResumeLayout(false);
            this.receiveToolbar.PerformLayout();
            this.sendPanel.ResumeLayout(false);
            this.sendBodyLayout.ResumeLayout(false);
            this.sendBoxHost.ResumeLayout(false);
            this.sendBoxHost.PerformLayout();
            this.sendHeaderLayout.ResumeLayout(false);
            this.sendTitleBar.ResumeLayout(false);
            this.sendTitleBar.PerformLayout();
            this.historyFlow.ResumeLayout(false);
            this.historyFlow.PerformLayout();
            this.sendToolbar.ResumeLayout(false);
            this.sendToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerIntervalInput)).EndInit();
            this.toolsPanel.ResumeLayout(false);
            this.toolsTabControl.ResumeLayout(false);
            this.quickSendTabPage.ResumeLayout(false);
            this.quickSendLayout.ResumeLayout(false);
            this.quickTopBar.ResumeLayout(false);
            this.quickGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.quickCommandsGrid)).EndInit();
            this.quickBottomBar.ResumeLayout(false);
            this.quickBottomBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.batchIntervalInput)).EndInit();
            this.autoReplyTabPage.ResumeLayout(false);
            this.autoReplyLayout.ResumeLayout(false);
            this.autoReplyLayout.PerformLayout();
            this.autoReplyTopBar.ResumeLayout(false);
            this.autoReplyTopBar.PerformLayout();
            this.importExportFlow.ResumeLayout(false);
            this.templatesGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.templatesGrid)).EndInit();
            this.templateButtonsFlow.ResumeLayout(false);
            this.replyFramesGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.replyFramesGrid)).EndInit();
            this.frameButtonsFlow.ResumeLayout(false);
            this.checksumTabPage.ResumeLayout(false);
            this.checksumLayout.ResumeLayout(false);
            this.checksumTopBar.ResumeLayout(false);
            this.checksumTopBar.PerformLayout();
            this.checksumActionsFlow.ResumeLayout(false);
            this.checksumInputHost.ResumeLayout(false);
            this.checksumInputHost.PerformLayout();
            this.checksumGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checksumResultsGrid)).EndInit();
            this.plotterTabPage.ResumeLayout(false);
            this.plotterLayout.ResumeLayout(false);
            this.plotterTopBar.ResumeLayout(false);
            this.plotterTopBar.PerformLayout();
            this.waveformPlotHost.ResumeLayout(false);
            this.plotterBottomBar.ResumeLayout(false);
            this.plotterBottomBar.PerformLayout();
            this.protocolTabPage.ResumeLayout(false);
            this.protocolLayout.ResumeLayout(false);
            this.protocolTopBar.ResumeLayout(false);
            this.protocolTopBar.PerformLayout();
            this.protocolInnerTabs.ResumeLayout(false);
            this.protocolConfigSubTab.ResumeLayout(false);
            this.protocolConfigLayout.ResumeLayout(false);
            this.protocolConfigLayout.PerformLayout();
            this.protocolRulesGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.protocolRulesGrid)).EndInit();
            this.protocolFrameOptionsBar.ResumeLayout(false);
            this.protocolFrameOptionsBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.protocolLenOffInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.protocolLenExtraInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.protocolCrcStartInput)).EndInit();
            this.protocolRuleButtonsFlow.ResumeLayout(false);
            this.protocolFieldsGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.protocolFieldsGrid)).EndInit();
            this.protocolFieldButtonsFlow.ResumeLayout(false);
            this.protocolLogSubTab.ResumeLayout(false);
            this.protocolLogLayout.ResumeLayout(false);
            this.protocolLogTopBar.ResumeLayout(false);
            this.protocolLogTopBar.PerformLayout();
            this.protocolLogGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.protocolLogGrid)).EndInit();
            this.protocolLogDetailHost.ResumeLayout(false);
            this.protocolLogDetailHost.PerformLayout();
            this.statusPanel.ResumeLayout(false);
            this.statusPanel.PerformLayout();
            this.statusRightFlow.ResumeLayout(false);
            this.statusRightFlow.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel headerPanel;
        private SComAssistant.Controls.CardPanel headerAccentBar;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private SComAssistant.Controls.RoundedButton moreToolsButton;
        private System.Windows.Forms.SplitContainer workspaceSplit;
        private SComAssistant.Controls.CardPanel connectionPanel;
        private System.Windows.Forms.Panel connectionHeaderPanel;
        private System.Windows.Forms.Label connectionTitleLabel;
        private SComAssistant.Controls.RoundedButton defaultConfigButton;
        private System.Windows.Forms.Label connectionSubtitleLabel;
        private System.Windows.Forms.Panel connectionHeaderDivider;
        private System.Windows.Forms.Panel connectionFieldsScroll;
        private System.Windows.Forms.TableLayoutPanel connectionFieldsLayout;
        private System.Windows.Forms.Label portLabel;
        private System.Windows.Forms.TableLayoutPanel portRowLayout;
        private System.Windows.Forms.ComboBox portSelector;
        private SComAssistant.Controls.RoundedButton refreshPortsButton;
        private System.Windows.Forms.TableLayoutPanel baudParityRowLayout;
        private System.Windows.Forms.Label baudLabel;
        private System.Windows.Forms.ComboBox baudSelector;
        private System.Windows.Forms.TableLayoutPanel bitsRowLayout;
        private System.Windows.Forms.Label dataBitsLabel;
        private System.Windows.Forms.Label stopBitsLabel;
        private System.Windows.Forms.ComboBox dataBitsSelector;
        private System.Windows.Forms.ComboBox stopBitsSelector;
        private System.Windows.Forms.Label parityLabel;
        private System.Windows.Forms.ComboBox paritySelector;
        private System.Windows.Forms.Label flowLabel;
        private System.Windows.Forms.FlowLayoutPanel flowRowPanel;
        private System.Windows.Forms.RadioButton noFlowToggle;
        private System.Windows.Forms.RadioButton rtsFlowToggle;
        private System.Windows.Forms.Label linesLabel;
        private System.Windows.Forms.FlowLayoutPanel linesRowPanel;
        private System.Windows.Forms.CheckBox dtrToggle;
        private System.Windows.Forms.CheckBox rtsLineToggle;
        private System.Windows.Forms.Panel connectionFooterPanel;
        private SComAssistant.Controls.RoundedButton connectButton;
        private SComAssistant.Controls.CardPanel connectionStatusBadge;
        private System.Windows.Forms.Label connectionStatus;
        private System.Windows.Forms.SplitContainer utilitySplit;
        private System.Windows.Forms.TableLayoutPanel consoleLayout;
        private SComAssistant.Controls.CardPanel receivePanel;
        private System.Windows.Forms.TableLayoutPanel receiveHeaderLayout;
        private System.Windows.Forms.Panel receiveTitleBar;
        private System.Windows.Forms.Label receiveTitleLabel;
        private System.Windows.Forms.FlowLayoutPanel receiveActionsFlow;
        private SComAssistant.Controls.RoundedButton pauseDisplayButton;
        private SComAssistant.Controls.RoundedButton saveLogButton;
        private SComAssistant.Controls.RoundedButton clearReceiveButton;
        private System.Windows.Forms.Panel receiveDivider1;
        private System.Windows.Forms.FlowLayoutPanel receiveToolbar;
        private System.Windows.Forms.CheckBox hexReceiveToggle;
        private System.Windows.Forms.CheckBox timestampToggle;
        private System.Windows.Forms.CheckBox showTxEchoToggle;
        private System.Windows.Forms.CheckBox wordWrapToggle;
        private System.Windows.Forms.Label encodingLabel;
        private System.Windows.Forms.ComboBox encodingSelector;
        private System.Windows.Forms.Panel receiveDivider2;
        private System.Windows.Forms.Panel receiveBodyOuter;
        private SComAssistant.Controls.CardPanel receiveBoxHost;
        private System.Windows.Forms.RichTextBox receiveBox;
        private System.Windows.Forms.ContextMenuStrip receiveContextMenu;
        private System.Windows.Forms.ToolStripMenuItem copyMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectAllMenuItem;
        private System.Windows.Forms.ToolStripSeparator menuSeparator1;
        private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearMenuItem;
        private SComAssistant.Controls.CardPanel sendPanel;
        private System.Windows.Forms.TableLayoutPanel sendHeaderLayout;
        private System.Windows.Forms.Panel sendTitleBar;
        private System.Windows.Forms.Label sendTitleLabel;
        private System.Windows.Forms.FlowLayoutPanel historyFlow;
        private System.Windows.Forms.Label checksumLabel;
        private System.Windows.Forms.ComboBox checksumModeSelector;
        private System.Windows.Forms.Label historyLabel;
        private System.Windows.Forms.ComboBox sendHistorySelector;
        private System.Windows.Forms.Panel sendDivider1;
        private System.Windows.Forms.FlowLayoutPanel sendToolbar;
        private System.Windows.Forms.CheckBox hexSendToggle;
        private System.Windows.Forms.Label lineEndingLabel;
        private System.Windows.Forms.ComboBox lineEndingSelector;
        private System.Windows.Forms.CheckBox timerSendToggle;
        private System.Windows.Forms.NumericUpDown timerIntervalInput;
        private System.Windows.Forms.Label timerUnitLabel;
        private System.Windows.Forms.Panel sendDivider2;
        private System.Windows.Forms.TableLayoutPanel sendBodyLayout;
        private SComAssistant.Controls.CardPanel sendBoxHost;
        private System.Windows.Forms.TextBox sendBox;
        private SComAssistant.Controls.RoundedButton sendButton;
        private SComAssistant.Controls.CardPanel toolsPanel;
        private System.Windows.Forms.TabControl toolsTabControl;
        private System.Windows.Forms.TabPage quickSendTabPage;
        private System.Windows.Forms.TableLayoutPanel quickSendLayout;
        private System.Windows.Forms.FlowLayoutPanel quickTopBar;
        private SComAssistant.Controls.RoundedButton addQuickCmdButton;
        private SComAssistant.Controls.RoundedButton removeQuickCmdButton;
        private SComAssistant.Controls.RoundedButton moveUpQuickCmdButton;
        private SComAssistant.Controls.RoundedButton moveDownQuickCmdButton;
        private SComAssistant.Controls.CardPanel quickGridHost;
        private System.Windows.Forms.DataGridView quickCommandsGrid;
        private System.Windows.Forms.DataGridViewCheckBoxColumn quickEnabledColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quickNameColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn quickHexColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quickPayloadColumn;
        private System.Windows.Forms.DataGridViewButtonColumn quickSendActionColumn;
        private System.Windows.Forms.FlowLayoutPanel quickBottomBar;
        private System.Windows.Forms.Label batchIntervalLabel;
        private System.Windows.Forms.NumericUpDown batchIntervalInput;
        private System.Windows.Forms.Label batchUnitLabel;
        private SComAssistant.Controls.RoundedButton batchSendButton;
        private System.Windows.Forms.TabPage autoReplyTabPage;
        private System.Windows.Forms.TableLayoutPanel autoReplyLayout;
        private System.Windows.Forms.Panel autoReplyTopBar;
        private System.Windows.Forms.CheckBox autoReplyToggle;
        private System.Windows.Forms.FlowLayoutPanel importExportFlow;
        private SComAssistant.Controls.RoundedButton importTemplatesButton;
        private SComAssistant.Controls.RoundedButton exportTemplatesButton;
        private System.Windows.Forms.Label autoReplyTriggerLabel;
        private SComAssistant.Controls.CardPanel templatesGridHost;
        private System.Windows.Forms.DataGridView templatesGrid;
        private System.Windows.Forms.DataGridViewCheckBoxColumn templateEnabledColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn templateNameColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn templateAsciiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn templateTriggerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn templateHitCountColumn;
        private System.Windows.Forms.FlowLayoutPanel templateButtonsFlow;
        private SComAssistant.Controls.RoundedButton addTemplateButton;
        private SComAssistant.Controls.RoundedButton removeTemplateButton;
        private System.Windows.Forms.Label autoReplyHintLabel;
        private SComAssistant.Controls.CardPanel replyFramesGridHost;
        private System.Windows.Forms.DataGridView replyFramesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn replyDelayColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn replyDataColumn;
        private System.Windows.Forms.FlowLayoutPanel frameButtonsFlow;
        private SComAssistant.Controls.RoundedButton addReplyFrameButton;
        private SComAssistant.Controls.RoundedButton removeReplyFrameButton;
        private System.Windows.Forms.TabPage checksumTabPage;
        private System.Windows.Forms.TableLayoutPanel checksumLayout;
        private System.Windows.Forms.Panel checksumTopBar;
        private System.Windows.Forms.Label checksumInputLabel;
        private System.Windows.Forms.FlowLayoutPanel checksumActionsFlow;
        private SComAssistant.Controls.RoundedButton syncFromSendButton;
        private SComAssistant.Controls.RoundedButton clearChecksumButton;
        private SComAssistant.Controls.CardPanel checksumInputHost;
        private System.Windows.Forms.TextBox checksumInputBox;
        private System.Windows.Forms.Label checksumStatusLabel;
        private SComAssistant.Controls.CardPanel checksumGridHost;
        private System.Windows.Forms.DataGridView checksumResultsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn checksumAlgoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn checksumHexColumn;
        private System.Windows.Forms.DataGridViewButtonColumn checksumApplyColumn;
        private System.Windows.Forms.TabPage plotterTabPage;
        private System.Windows.Forms.TableLayoutPanel plotterLayout;
        private System.Windows.Forms.FlowLayoutPanel plotterTopBar;
        private System.Windows.Forms.CheckBox plotEnableToggle;
        private SComAssistant.Controls.RoundedButton plotPauseButton;
        private SComAssistant.Controls.RoundedButton plotClearButton;
        private SComAssistant.Controls.CardPanel waveformPlotHost;
        private SComAssistant.Controls.WaveformPlotControl waveformPlot;
        private System.Windows.Forms.FlowLayoutPanel plotterBottomBar;
        private System.Windows.Forms.Label plotPointsLabel;
        private System.Windows.Forms.ComboBox plotPointsSelector;
        private SComAssistant.Controls.RoundedButton exportPlotCsvButton;
        private System.Windows.Forms.TabPage protocolTabPage;
        private System.Windows.Forms.TableLayoutPanel protocolLayout;
        private System.Windows.Forms.FlowLayoutPanel protocolTopBar;
        private System.Windows.Forms.CheckBox protocolEnableToggle;
        private System.Windows.Forms.Label protocolDisplayModeLabel;
        private System.Windows.Forms.ComboBox protocolDisplayModeSelector;
        private SComAssistant.Controls.RoundedButton protocolImportButton;
        private SComAssistant.Controls.RoundedButton protocolExportButton;
        private System.Windows.Forms.TabControl protocolInnerTabs;
        private System.Windows.Forms.TabPage protocolConfigSubTab;
        private System.Windows.Forms.TableLayoutPanel protocolConfigLayout;
        private System.Windows.Forms.Label protocolRulesHeaderLabel;
        private SComAssistant.Controls.CardPanel protocolRulesGridHost;
        private System.Windows.Forms.DataGridView protocolRulesGrid;
        private System.Windows.Forms.DataGridViewCheckBoxColumn protocolRuleEnabledColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolRuleNameColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn protocolRuleDirColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolRulePatternColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolRuleLenColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn protocolRuleChecksumColumn;
        private System.Windows.Forms.FlowLayoutPanel protocolFrameOptionsBar;
        private System.Windows.Forms.Label protocolLenOffLabel;
        private System.Windows.Forms.NumericUpDown protocolLenOffInput;
        private System.Windows.Forms.Label protocolLenExtraLabel;
        private System.Windows.Forms.NumericUpDown protocolLenExtraInput;
        private System.Windows.Forms.Label protocolCrcStartLabel;
        private System.Windows.Forms.NumericUpDown protocolCrcStartInput;
        private System.Windows.Forms.Label protocolTailLabel;
        private System.Windows.Forms.TextBox protocolTailInput;
        private System.Windows.Forms.FlowLayoutPanel protocolRuleButtonsFlow;
        private SComAssistant.Controls.RoundedButton addProtocolRuleButton;
        private SComAssistant.Controls.RoundedButton removeProtocolRuleButton;
        private SComAssistant.Controls.RoundedButton exportProtocolTemplateButton;
        private SComAssistant.Controls.RoundedButton aiImportProtocolButton;
        private System.Windows.Forms.Label protocolFieldsHeaderLabel;
        private SComAssistant.Controls.CardPanel protocolFieldsGridHost;
        private System.Windows.Forms.DataGridView protocolFieldsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldOffsetColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldLenColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn protocolFieldTypeColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn protocolFieldEndianColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldBitColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldScaleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldValOffsetColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldUnitColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolFieldEnumColumn;
        private System.Windows.Forms.FlowLayoutPanel protocolFieldButtonsFlow;
        private SComAssistant.Controls.RoundedButton addProtocolFieldButton;
        private SComAssistant.Controls.RoundedButton removeProtocolFieldButton;
        private SComAssistant.Controls.RoundedButton moveUpProtocolFieldButton;
        private SComAssistant.Controls.RoundedButton moveDownProtocolFieldButton;
        private System.Windows.Forms.TabPage protocolLogSubTab;
        private System.Windows.Forms.TableLayoutPanel protocolLogLayout;
        private System.Windows.Forms.FlowLayoutPanel protocolLogTopBar;
        private SComAssistant.Controls.RoundedButton clearProtocolLogButton;
        private SComAssistant.Controls.RoundedButton exportProtocolLogButton;
        private System.Windows.Forms.Label protocolLogCountLabel;
        private SComAssistant.Controls.CardPanel protocolLogGridHost;
        private System.Windows.Forms.DataGridView protocolLogGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolLogTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolLogDirColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolLogRuleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolLogCrcColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn protocolLogSummaryColumn;
        private SComAssistant.Controls.CardPanel protocolLogDetailHost;
        private System.Windows.Forms.TextBox protocolLogDetailBox;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Label readyLabel;
        private System.Windows.Forms.FlowLayoutPanel statusRightFlow;
        private System.Windows.Forms.Label byteCountLabel;
        private SComAssistant.Controls.RoundedButton resetCountersButton;
        private System.Windows.Forms.Timer uiFlushTimer;
        private System.Windows.Forms.Timer periodicSendTimer;
        private System.Windows.Forms.Timer portDebounceTimer;
    }
}
