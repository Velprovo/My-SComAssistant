using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using SComAssistant.Models;
using SComAssistant.Services;

namespace SComAssistant
{
    public partial class AiProtocolImportForm : Form
    {
        private static readonly Color AccentColor = Color.FromArgb(37, 99, 235);
        private static readonly Color AccentHoverColor = Color.FromArgb(29, 78, 216);
        private static readonly Color AccentPressedColor = Color.FromArgb(30, 64, 175);
        private static readonly Color CancelRedColor = Color.FromArgb(220, 38, 38);
        private static readonly Color CancelRedHoverColor = Color.FromArgb(185, 28, 28);
        private static readonly Color CancelRedPressedColor = Color.FromArgb(153, 27, 27);
        private static readonly Color StatusOkColor = Color.FromArgb(5, 150, 105);
        private static readonly Color StatusWarnColor = Color.FromArgb(180, 83, 9);
        private static readonly Color StatusErrorColor = Color.FromArgb(220, 38, 38);
        private static readonly Color MutedColor = Color.FromArgb(100, 116, 139);

        private readonly List<AttachedImageItem> attachedImages = new List<AttachedImageItem>();
        private readonly List<ProtocolRuleConfig> parsedRules = new List<ProtocolRuleConfig>();
        private CancellationTokenSource activeRequestCts;
        private bool loadingPresets;
        private int pastedImageCounter;

        public List<ProtocolRuleConfig> ParsedRules
        {
            get { return parsedRules; }
        }

        public bool ReplaceExisting
        {
            get { return replaceModeRadio.Checked; }
        }

        public string SelectedPreset
        {
            get
            {
                var p = providerSelector.SelectedItem as AiProviderPreset;
                return p != null ? p.Name : "DeepSeek";
            }
        }

        public string ApiBaseUrl
        {
            get { return (baseUrlBox.Text ?? string.Empty).Trim(); }
        }

        public string ApiModel
        {
            get { return (modelBox.Text ?? string.Empty).Trim(); }
        }

        public string ProtectedApiKey
        {
            get { return SecretProtector.Protect((apiKeyBox.Text ?? string.Empty).Trim()); }
        }

        public AiProtocolImportForm()
            : this(null)
        {
        }

        public AiProtocolImportForm(AppConfig config)
        {
            InitializeComponent();
            var appIcon = Form1.LoadApplicationIcon();
            if (appIcon != null)
                Icon = appIcon;
            ApplyHeaderAlignments();
            LoadPresets(config);
            FormClosing += AiProtocolImportForm_FormClosing;
        }

        private void ApplyHeaderAlignments()
        {
            prevDirColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            prevDirColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            prevLenColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            prevLenColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            prevFieldCountColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            prevFieldCountColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void LoadPresets(AppConfig config)
        {
            loadingPresets = true;
            try
            {
                providerSelector.Items.Clear();
                for (var i = 0; i < AiProtocolAssistant.Presets.Length; i++)
                    providerSelector.Items.Add(AiProtocolAssistant.Presets[i]);

                var presetName = config != null ? config.AiProviderPreset : "DeepSeek";
                var matched = 0;
                for (var i = 0; i < AiProtocolAssistant.Presets.Length; i++)
                {
                    if (string.Equals(AiProtocolAssistant.Presets[i].Name, presetName, StringComparison.OrdinalIgnoreCase))
                    {
                        matched = i;
                        break;
                    }
                }
                providerSelector.SelectedIndex = matched;

                var chosen = AiProtocolAssistant.Presets[matched];
                baseUrlBox.Text = (config != null && !string.IsNullOrWhiteSpace(config.AiBaseUrl))
                    ? config.AiBaseUrl
                    : chosen.BaseUrl;
                modelBox.Text = (config != null && !string.IsNullOrWhiteSpace(config.AiModel))
                    ? config.AiModel
                    : chosen.DefaultModel;
                apiKeyBox.Text = config != null ? SecretProtector.Unprotect(config.AiApiKeyProtected) : string.Empty;
            }
            finally
            {
                loadingPresets = false;
            }
        }

        private void AiProtocolImportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CancelActiveRequest();
        }

        private void CancelActiveRequest()
        {
            var cts = activeRequestCts;
            if (cts == null)
                return;

            try { cts.Cancel(); } catch { }
        }

        private void ProviderSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadingPresets)
                return;

            var preset = providerSelector.SelectedItem as AiProviderPreset;
            if (preset == null)
                return;

            if (!string.IsNullOrEmpty(preset.BaseUrl))
                baseUrlBox.Text = preset.BaseUrl;
            if (!string.IsNullOrEmpty(preset.DefaultModel))
                modelBox.Text = preset.DefaultModel;

            if (!preset.RequiresApiKey)
                SetApiStatus("本地/自定义接口可留空 API Key", MutedColor);
            else if (preset.SupportsVisionHint)
                SetApiStatus("当前默认模型支持截图识图", StatusOkColor);
            else
                SetApiStatus("如上传截图，请切换至支持视觉的模型", StatusWarnColor);
        }

        private void ShowKeyToggle_CheckedChanged(object sender, EventArgs e)
        {
            apiKeyBox.UseSystemPasswordChar = !showKeyToggle.Checked;
        }

        private void SetApiStatus(string text, Color color)
        {
            apiStatusLabel.Text = text;
            apiStatusLabel.ForeColor = color;
        }

        private void SetManualStatus(string text, Color color)
        {
            manualStatusLabel.Text = text;
            manualStatusLabel.ForeColor = color;
        }

        private void ImportDocButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "选择协议文档";
                dialog.Filter = "协议文档 (*.xlsx;*.docx;*.csv;*.txt;*.md;*.json)|*.xlsx;*.docx;*.csv;*.txt;*.md;*.json|所有文件 (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var text = ProtocolDocumentReader.ExtractTextFromFile(dialog.FileName);
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        SetApiStatus("文档内容为空", StatusWarnColor);
                        return;
                    }

                    var header = "【文件: " + Path.GetFileName(dialog.FileName) + "】\r\n";
                    if (string.IsNullOrWhiteSpace(sourceTextBox.Text))
                        sourceTextBox.Text = header + text;
                    else
                        sourceTextBox.AppendText("\r\n\r\n" + header + text);

                    SetApiStatus("已读取文档：" + Path.GetFileName(dialog.FileName) + "（" + text.Length + " 字）", StatusOkColor);
                    SetManualStatus("已载入文档，可点击“复制提示词 + 协议内容”", StatusOkColor);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "读取文档失败：" + ex.Message, "读取失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddImageButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "选择协议截图";
                dialog.Multiselect = true;
                dialog.Filter = "图片文件 (*.png;*.jpg;*.jpeg;*.bmp;*.webp)|*.png;*.jpg;*.jpeg;*.bmp;*.webp|所有文件 (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                var added = 0;
                for (var i = 0; i < dialog.FileNames.Length; i++)
                {
                    try
                    {
                        var item = ProtocolDocumentReader.LoadImageFromFile(dialog.FileNames[i]);
                        attachedImages.Add(item);
                        imagesListBox.Items.Add(item);
                        added++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "读取图片失败（" + Path.GetFileName(dialog.FileNames[i]) + "）：" + ex.Message, "图片错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (added > 0)
                    SetApiStatus("已添加 " + added + " 张截图（请使用支持视觉的模型）", StatusOkColor);
            }
        }

        private void PasteImageButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Clipboard.ContainsImage())
                {
                    SetApiStatus("剪贴板中无图片（可用 Win+Shift+S 截图后再粘贴）", StatusWarnColor);
                    return;
                }

                using (var img = Clipboard.GetImage())
                {
                    if (img == null)
                        return;

                    pastedImageCounter++;
                    var item = ProtocolDocumentReader.LoadImageFromBitmap(img, "剪贴板截图 " + pastedImageCounter);
                    attachedImages.Add(item);
                    imagesListBox.Items.Add(item);
                    SetApiStatus("已粘贴截图：" + item.DisplayName, StatusOkColor);
                }
            }
            catch (Exception ex)
            {
                SetApiStatus("粘贴截图失败：" + ex.Message, StatusErrorColor);
            }
        }

        private void RemoveImageButton_Click(object sender, EventArgs e)
        {
            var idx = imagesListBox.SelectedIndex;
            if (idx < 0 || idx >= attachedImages.Count)
                return;

            attachedImages.RemoveAt(idx);
            imagesListBox.Items.RemoveAt(idx);
        }

        private void ClearInputButton_Click(object sender, EventArgs e)
        {
            sourceTextBox.Clear();
            attachedImages.Clear();
            imagesListBox.Items.Clear();
            extraHintBox.Clear();
            SetApiStatus("已清空输入内容", MutedColor);
        }

        private async void RunAiButton_Click(object sender, EventArgs e)
        {
            if (activeRequestCts != null)
            {
                CancelActiveRequest();
                SetApiStatus("正在取消请求...", StatusWarnColor);
                return;
            }

            if (string.IsNullOrWhiteSpace(sourceTextBox.Text) && attachedImages.Count == 0)
            {
                SetApiStatus("请先导入文档、粘贴文本或添加协议截图", StatusWarnColor);
                return;
            }

            var preset = providerSelector.SelectedItem as AiProviderPreset;
            if (preset != null && preset.RequiresApiKey && string.IsNullOrWhiteSpace(apiKeyBox.Text))
            {
                SetApiStatus("请填写 API Key，或切换到“手动网页 AI”页", StatusWarnColor);
                apiKeyBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(baseUrlBox.Text) || string.IsNullOrWhiteSpace(modelBox.Text))
            {
                SetApiStatus("请填写 API 地址和模型名称", StatusWarnColor);
                return;
            }

            var cts = new CancellationTokenSource();
            activeRequestCts = cts;
            SetBusyState(true);
            SetApiStatus("正在调用 AI 解析协议，请稍候...", AccentColor);

            try
            {
                var responseText = await AiProtocolAssistant.AnalyzeWithApiAsync(
                    baseUrlBox.Text,
                    apiKeyBox.Text,
                    modelBox.Text,
                    sourceTextBox.Text,
                    extraHintBox.Text,
                    attachedImages,
                    cts.Token);

                rawJsonBox.Text = responseText;
                var rules = AiProtocolAssistant.ParseRulesFromAiResponse(responseText);
                ApplyParsedRulesPreview(rules, true);
                SetApiStatus("解析完成！共汇总 " + rules.Count + " 条协议规则", StatusOkColor);
            }
            catch (OperationCanceledException)
            {
                SetApiStatus("已取消 AI 请求", MutedColor);
            }
            catch (Exception ex)
            {
                SetApiStatus("解析失败：" + ex.Message, StatusErrorColor);
                MessageBox.Show(this, ex.Message, "AI 解析失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                activeRequestCts = null;
                cts.Dispose();
                if (!IsDisposed)
                    SetBusyState(false);
            }
        }

        private void SetBusyState(bool busy)
        {
            providerSelector.Enabled = !busy;
            modelBox.Enabled = !busy;
            baseUrlBox.Enabled = !busy;
            apiKeyBox.Enabled = !busy;
            importDocButton.Enabled = !busy;
            addImageButton.Enabled = !busy;
            pasteImageButton.Enabled = !busy;
            clearInputButton.Enabled = !busy;
            removeImageButton.Enabled = !busy;
            confirmImportButton.Enabled = !busy && parsedRules.Count > 0;

            if (busy)
            {
                runAiButton.Text = "取消解析";
                runAiButton.SetPalette(CancelRedColor, CancelRedHoverColor, CancelRedPressedColor, Color.White, Color.Transparent, 0f);
            }
            else
            {
                runAiButton.Text = "开始 AI 解析";
                runAiButton.SetPalette(AccentColor, AccentHoverColor, AccentPressedColor, Color.White, Color.Transparent, 0f);
            }
        }

        private void CopyPromptButton_Click(object sender, EventArgs e)
        {
            var prompt = AiProtocolAssistant.BuildCopyablePrompt(sourceTextBox.Text, extraHintBox.Text);
            Clipboard.SetText(prompt);
            SetManualStatus("已复制完整提示词（" + prompt.Length + " 字），请粘贴到网页 AI", StatusOkColor);
        }

        private void CopySystemOnlyButton_Click(object sender, EventArgs e)
        {
            var prompt = AiProtocolAssistant.BuildWebAiSystemPrompt();
            Clipboard.SetText(prompt);
            SetManualStatus("已复制纯规则提示词（含生成 .json 下载文件要求）", StatusOkColor);
        }

        private void ImportAiFileButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "导入 AI 生成的协议文件";
                dialog.Filter = "AI 导出协议文件 (*.json;*.txt;*.md;*.csv)|*.json;*.txt;*.md;*.csv|所有文件 (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var ext = (Path.GetExtension(dialog.FileName) ?? string.Empty).ToLowerInvariant();
                    if (ext == ".csv")
                    {
                        var csvRules = ProtocolTableCodec.ImportCsv(dialog.FileName);
                        if (csvRules.Count == 0)
                        {
                            SetManualStatus("CSV 文件中未解析到协议规则", StatusWarnColor);
                            return;
                        }
                        ApplyParsedRulesPreview(csvRules, true);
                        var msg = "已从文件解析 " + csvRules.Count + " 条协议规则（" + Path.GetFileName(dialog.FileName) + "）";
                        SetManualStatus(msg, StatusOkColor);
                        SetApiStatus(msg, StatusOkColor);
                        return;
                    }

                    var text = ProtocolDocumentReader.ExtractTextFromFile(dialog.FileName, 0);
                    rawJsonBox.Text = text;
                    TryParseRawJson(text, false);
                    if (parsedRules.Count > 0)
                    {
                        var okMsg = "已从文件解析 " + parsedRules.Count + " 条协议规则（" + Path.GetFileName(dialog.FileName) + "）";
                        SetManualStatus(okMsg, StatusOkColor);
                        SetApiStatus(okMsg, StatusOkColor);
                    }
                }
                catch (Exception ex)
                {
                    SetManualStatus("读取文件失败：" + ex.Message, StatusErrorColor);
                    MessageBox.Show(this, "读取 AI 文件失败：" + ex.Message, "导入失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PasteJsonButton_Click(object sender, EventArgs e)
        {
            if (!Clipboard.ContainsText())
            {
                SetManualStatus("剪贴板中没有文本，请先复制 AI 返回的 JSON", StatusWarnColor);
                return;
            }

            var text = Clipboard.GetText();
            rawJsonBox.Text = text;
            TryParseRawJson(text, true);
        }

        private void ParseRawJsonButton_Click(object sender, EventArgs e)
        {
            TryParseRawJson(rawJsonBox.Text, false);
        }

        private void TryParseRawJson(string text, bool fromClipboard)
        {
            try
            {
                var rules = AiProtocolAssistant.ParseRulesFromAiResponse(text);
                ApplyParsedRulesPreview(rules, true);
                var msg = "成功解析 " + rules.Count + " 条协议规则！确认无误后点击“确认导入”";
                SetManualStatus(msg, StatusOkColor);
                SetApiStatus(msg, StatusOkColor);
            }
            catch (Exception ex)
            {
                var msg = (fromClipboard ? "剪贴板" : "JSON") + " 解析失败：" + ex.Message;
                SetManualStatus(msg, StatusErrorColor);
                SetApiStatus(msg, StatusErrorColor);
                previewTabControl.SelectedIndex = 1;
            }
        }

        private void ApplyParsedRulesPreview(List<ProtocolRuleConfig> rules, bool formatJson)
        {
            parsedRules.Clear();
            previewRulesGrid.Rows.Clear();
            previewFieldsBox.Clear();

            var totalFields = 0;
            for (var i = 0; i < rules.Count; i++)
            {
                var r = rules[i];
                parsedRules.Add(r);
                var fieldCount = r.Fields != null ? r.Fields.Count : 0;
                totalFields += fieldCount;

                var lenDisplay = r.FixedLength > 0
                    ? r.FixedLength.ToString()
                    : (r.LengthByteOffset >= 0 ? ("L@" + r.LengthByteOffset) : "变长");

                previewRulesGrid.Rows.Add(
                    r.Name,
                    ProtocolRuleConfig.NormalizeDirection(r.Direction),
                    r.MatchPattern,
                    lenDisplay,
                    ProtocolTableCodec.GetChecksumDisplayName(r.ChecksumModeIndex),
                    fieldCount.ToString());
            }

            if (formatJson)
                rawJsonBox.Text = AiProtocolAssistant.FormatRulesAsJson(parsedRules);

            summaryLabel.Text = "已汇总 " + parsedRules.Count + " 条协议 / " + totalFields + " 个字段";
            summaryLabel.ForeColor = StatusOkColor;
            confirmImportButton.Enabled = parsedRules.Count > 0;

            if (previewRulesGrid.Rows.Count > 0)
            {
                previewRulesGrid.ClearSelection();
                previewRulesGrid.Rows[0].Selected = true;
                ShowSelectedRuleDetail(0);
                previewTabControl.SelectedIndex = 0;
            }
        }

        private void PreviewRulesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (previewRulesGrid.SelectedRows.Count == 0)
                return;

            ShowSelectedRuleDetail(previewRulesGrid.SelectedRows[0].Index);
        }

        private void ShowSelectedRuleDetail(int index)
        {
            if (index < 0 || index >= parsedRules.Count)
            {
                previewFieldsBox.Clear();
                return;
            }

            var rule = parsedRules[index];
            var sb = new StringBuilder();
            sb.Append("协议: ").Append(rule.Name)
              .Append("  [").Append(ProtocolRuleConfig.NormalizeDirection(rule.Direction)).AppendLine("]");
            sb.Append("特征: ").Append(rule.MatchPattern)
              .Append(" | 校验: ").Append(ProtocolTableCodec.GetChecksumDisplayName(rule.ChecksumModeIndex))
              .Append(" (起").Append(rule.ChecksumStartOffset).Append(')').AppendLine();
            sb.Append("拆帧: ");
            if (rule.FixedLength > 0)
                sb.Append("固定 ").Append(rule.FixedLength).Append(" 字节");
            else if (rule.LengthByteOffset >= 0)
                sb.Append("长度字节@").Append(rule.LengthByteOffset).Append(" + ").Append(rule.LengthExtraBytes);
            else if (!string.IsNullOrEmpty(rule.TailHex))
                sb.Append("帧尾 ").Append(rule.TailHex);
            else
                sb.Append("帧间隔超时");
            sb.AppendLine();
            sb.AppendLine("字段:");

            if (rule.Fields == null || rule.Fields.Count == 0)
            {
                sb.AppendLine("  (无字段定义)");
            }
            else
            {
                for (var i = 0; i < rule.Fields.Count; i++)
                {
                    var f = rule.Fields[i];
                    sb.Append("  [").Append(f.ByteOffset).Append("..").Append(f.ByteLength).Append("] ")
                      .Append(f.Name).Append(" (").Append(f.DataType).Append('/').Append(f.Endian).Append(')');
                    if (!string.IsNullOrEmpty(f.BitRange))
                        sb.Append(" bit:").Append(f.BitRange);
                    if (Math.Abs(f.Scale - 1.0) > 1e-12 || Math.Abs(f.Offset) > 1e-12)
                        sb.Append(" *").Append(f.Scale).Append('+').Append(f.Offset);
                    if (!string.IsNullOrEmpty(f.Unit))
                        sb.Append(' ').Append(f.Unit);
                    if (!string.IsNullOrEmpty(f.EnumMap))
                        sb.Append("  {").Append(f.EnumMap).Append('}');
                    sb.AppendLine();
                }
            }

            previewFieldsBox.Text = sb.ToString().TrimEnd();
        }

        private void ConfirmImportButton_Click(object sender, EventArgs e)
        {
            if (parsedRules.Count == 0)
                return;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            CancelActiveRequest();
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
