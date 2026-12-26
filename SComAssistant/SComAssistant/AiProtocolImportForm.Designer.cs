namespace SComAssistant
{
    partial class AiProtocolImportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.modeTabControl = new System.Windows.Forms.TabControl();
            this.apiModeTabPage = new System.Windows.Forms.TabPage();
            this.apiLayout = new System.Windows.Forms.TableLayoutPanel();
            this.apiRow1Flow = new System.Windows.Forms.FlowLayoutPanel();
            this.providerLabel = new System.Windows.Forms.Label();
            this.providerSelector = new System.Windows.Forms.ComboBox();
            this.modelLabel = new System.Windows.Forms.Label();
            this.modelBox = new System.Windows.Forms.TextBox();
            this.baseUrlLabel = new System.Windows.Forms.Label();
            this.baseUrlBox = new System.Windows.Forms.TextBox();
            this.apiRow2Flow = new System.Windows.Forms.FlowLayoutPanel();
            this.apiKeyLabel = new System.Windows.Forms.Label();
            this.apiKeyBox = new System.Windows.Forms.TextBox();
            this.showKeyToggle = new System.Windows.Forms.CheckBox();
            this.runAiButton = new SComAssistant.Controls.RoundedButton();
            this.apiStatusLabel = new System.Windows.Forms.Label();
            this.manualModeTabPage = new System.Windows.Forms.TabPage();
            this.manualLayout = new System.Windows.Forms.TableLayoutPanel();
            this.manualGuideLabel = new System.Windows.Forms.Label();
            this.manualButtonsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.copyPromptButton = new SComAssistant.Controls.RoundedButton();
            this.copySystemOnlyButton = new SComAssistant.Controls.RoundedButton();
            this.importAiFileButton = new SComAssistant.Controls.RoundedButton();
            this.pasteJsonButton = new SComAssistant.Controls.RoundedButton();
            this.manualStatusLabel = new System.Windows.Forms.Label();
            this.bodySplit = new System.Windows.Forms.SplitContainer();
            this.inputCard = new SComAssistant.Controls.CardPanel();
            this.inputLayout = new System.Windows.Forms.TableLayoutPanel();
            this.inputHeaderLabel = new System.Windows.Forms.Label();
            this.inputToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.importDocButton = new SComAssistant.Controls.RoundedButton();
            this.addImageButton = new SComAssistant.Controls.RoundedButton();
            this.pasteImageButton = new SComAssistant.Controls.RoundedButton();
            this.clearInputButton = new SComAssistant.Controls.RoundedButton();
            this.imagesBarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.imagesListBox = new System.Windows.Forms.ListBox();
            this.removeImageButton = new SComAssistant.Controls.RoundedButton();
            this.sourceTextHost = new SComAssistant.Controls.CardPanel();
            this.sourceTextBox = new System.Windows.Forms.TextBox();
            this.hintBarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.extraHintLabel = new System.Windows.Forms.Label();
            this.extraHintBox = new System.Windows.Forms.TextBox();
            this.previewCard = new SComAssistant.Controls.CardPanel();
            this.previewTabControl = new System.Windows.Forms.TabControl();
            this.previewRulesTabPage = new System.Windows.Forms.TabPage();
            this.previewRulesLayout = new System.Windows.Forms.TableLayoutPanel();
            this.previewRulesGridHost = new SComAssistant.Controls.CardPanel();
            this.previewRulesGrid = new System.Windows.Forms.DataGridView();
            this.prevNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prevDirColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prevPatternColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prevLenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prevChecksumColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prevFieldCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewFieldsHost = new SComAssistant.Controls.CardPanel();
            this.previewFieldsBox = new System.Windows.Forms.TextBox();
            this.previewJsonTabPage = new System.Windows.Forms.TabPage();
            this.previewJsonLayout = new System.Windows.Forms.TableLayoutPanel();
            this.rawJsonHost = new SComAssistant.Controls.CardPanel();
            this.rawJsonBox = new System.Windows.Forms.TextBox();
            this.jsonButtonsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.parseRawJsonButton = new SComAssistant.Controls.RoundedButton();
            this.jsonHintLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.footerLeftFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.appendModeRadio = new System.Windows.Forms.RadioButton();
            this.replaceModeRadio = new System.Windows.Forms.RadioButton();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.footerRightFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.confirmImportButton = new SComAssistant.Controls.RoundedButton();
            this.cancelButton = new SComAssistant.Controls.RoundedButton();
            this.mainLayout.SuspendLayout();
            this.modeTabControl.SuspendLayout();
            this.apiModeTabPage.SuspendLayout();
            this.apiLayout.SuspendLayout();
            this.apiRow1Flow.SuspendLayout();
            this.apiRow2Flow.SuspendLayout();
            this.manualModeTabPage.SuspendLayout();
            this.manualLayout.SuspendLayout();
            this.manualButtonsFlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bodySplit)).BeginInit();
            this.bodySplit.Panel1.SuspendLayout();
            this.bodySplit.Panel2.SuspendLayout();
            this.bodySplit.SuspendLayout();
            this.inputCard.SuspendLayout();
            this.inputLayout.SuspendLayout();
            this.inputToolbar.SuspendLayout();
            this.imagesBarLayout.SuspendLayout();
            this.sourceTextHost.SuspendLayout();
            this.hintBarLayout.SuspendLayout();
            this.previewCard.SuspendLayout();
            this.previewTabControl.SuspendLayout();
            this.previewRulesTabPage.SuspendLayout();
            this.previewRulesLayout.SuspendLayout();
            this.previewRulesGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.previewRulesGrid)).BeginInit();
            this.previewFieldsHost.SuspendLayout();
            this.previewJsonTabPage.SuspendLayout();
            this.previewJsonLayout.SuspendLayout();
            this.rawJsonHost.SuspendLayout();
            this.jsonButtonsFlow.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.footerLeftFlow.SuspendLayout();
            this.footerRightFlow.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayout
            // 
            this.mainLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.modeTabControl, 0, 0);
            this.mainLayout.Controls.Add(this.bodySplit, 0, 1);
            this.mainLayout.Controls.Add(this.footerPanel, 0, 2);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            this.mainLayout.RowCount = 3;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.mainLayout.Size = new System.Drawing.Size(880, 670);
            this.mainLayout.TabIndex = 0;
            // 
            // modeTabControl
            // 
            this.modeTabControl.Controls.Add(this.apiModeTabPage);
            this.modeTabControl.Controls.Add(this.manualModeTabPage);
            this.modeTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.modeTabControl.Location = new System.Drawing.Point(12, 10);
            this.modeTabControl.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.modeTabControl.Name = "modeTabControl";
            this.modeTabControl.SelectedIndex = 0;
            this.modeTabControl.Size = new System.Drawing.Size(856, 116);
            this.modeTabControl.TabIndex = 0;
            // 
            // apiModeTabPage
            // 
            this.apiModeTabPage.BackColor = System.Drawing.Color.White;
            this.apiModeTabPage.Controls.Add(this.apiLayout);
            this.apiModeTabPage.Location = new System.Drawing.Point(4, 25);
            this.apiModeTabPage.Name = "apiModeTabPage";
            this.apiModeTabPage.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.apiModeTabPage.Size = new System.Drawing.Size(848, 87);
            this.apiModeTabPage.TabIndex = 0;
            this.apiModeTabPage.Text = "直连 AI 接口（OpenAI 兼容）";
            // 
            // apiLayout
            // 
            this.apiLayout.ColumnCount = 1;
            this.apiLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.apiLayout.Controls.Add(this.apiRow1Flow, 0, 0);
            this.apiLayout.Controls.Add(this.apiRow2Flow, 0, 1);
            this.apiLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.apiLayout.Location = new System.Drawing.Point(8, 6);
            this.apiLayout.Name = "apiLayout";
            this.apiLayout.RowCount = 2;
            this.apiLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.apiLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.apiLayout.Size = new System.Drawing.Size(832, 75);
            this.apiLayout.TabIndex = 0;
            // 
            // apiRow1Flow
            // 
            this.apiRow1Flow.Controls.Add(this.providerLabel);
            this.apiRow1Flow.Controls.Add(this.providerSelector);
            this.apiRow1Flow.Controls.Add(this.modelLabel);
            this.apiRow1Flow.Controls.Add(this.modelBox);
            this.apiRow1Flow.Controls.Add(this.baseUrlLabel);
            this.apiRow1Flow.Controls.Add(this.baseUrlBox);
            this.apiRow1Flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.apiRow1Flow.Location = new System.Drawing.Point(0, 0);
            this.apiRow1Flow.Margin = new System.Windows.Forms.Padding(0);
            this.apiRow1Flow.Name = "apiRow1Flow";
            this.apiRow1Flow.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.apiRow1Flow.Size = new System.Drawing.Size(832, 36);
            this.apiRow1Flow.TabIndex = 0;
            this.apiRow1Flow.WrapContents = false;
            // 
            // providerLabel
            // 
            this.providerLabel.AutoSize = true;
            this.providerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.providerLabel.Location = new System.Drawing.Point(0, 9);
            this.providerLabel.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
            this.providerLabel.Name = "providerLabel";
            this.providerLabel.Size = new System.Drawing.Size(44, 17);
            this.providerLabel.TabIndex = 0;
            this.providerLabel.Text = "服务商";
            // 
            // providerSelector
            // 
            this.providerSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.providerSelector.DropDownWidth = 180;
            this.providerSelector.FormattingEnabled = true;
            this.providerSelector.Location = new System.Drawing.Point(48, 5);
            this.providerSelector.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
            this.providerSelector.Name = "providerSelector";
            this.providerSelector.Size = new System.Drawing.Size(156, 25);
            this.providerSelector.TabIndex = 1;
            this.providerSelector.SelectedIndexChanged += new System.EventHandler(this.ProviderSelector_SelectedIndexChanged);
            // 
            // modelLabel
            // 
            this.modelLabel.AutoSize = true;
            this.modelLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.modelLabel.Location = new System.Drawing.Point(216, 9);
            this.modelLabel.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(32, 17);
            this.modelLabel.TabIndex = 2;
            this.modelLabel.Text = "模型";
            // 
            // modelBox
            // 
            this.modelBox.Location = new System.Drawing.Point(252, 5);
            this.modelBox.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
            this.modelBox.Name = "modelBox";
            this.modelBox.Size = new System.Drawing.Size(158, 25);
            this.modelBox.TabIndex = 3;
            // 
            // baseUrlLabel
            // 
            this.baseUrlLabel.AutoSize = true;
            this.baseUrlLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.baseUrlLabel.Location = new System.Drawing.Point(422, 9);
            this.baseUrlLabel.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
            this.baseUrlLabel.Name = "baseUrlLabel";
            this.baseUrlLabel.Size = new System.Drawing.Size(52, 17);
            this.baseUrlLabel.TabIndex = 4;
            this.baseUrlLabel.Text = "API 地址";
            // 
            // baseUrlBox
            // 
            this.baseUrlBox.Location = new System.Drawing.Point(478, 5);
            this.baseUrlBox.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.baseUrlBox.Name = "baseUrlBox";
            this.baseUrlBox.Size = new System.Drawing.Size(346, 25);
            this.baseUrlBox.TabIndex = 5;
            // 
            // apiRow2Flow
            // 
            this.apiRow2Flow.Controls.Add(this.apiKeyLabel);
            this.apiRow2Flow.Controls.Add(this.apiKeyBox);
            this.apiRow2Flow.Controls.Add(this.showKeyToggle);
            this.apiRow2Flow.Controls.Add(this.runAiButton);
            this.apiRow2Flow.Controls.Add(this.apiStatusLabel);
            this.apiRow2Flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.apiRow2Flow.Location = new System.Drawing.Point(0, 36);
            this.apiRow2Flow.Margin = new System.Windows.Forms.Padding(0);
            this.apiRow2Flow.Name = "apiRow2Flow";
            this.apiRow2Flow.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.apiRow2Flow.Size = new System.Drawing.Size(832, 39);
            this.apiRow2Flow.TabIndex = 1;
            this.apiRow2Flow.WrapContents = false;
            // 
            // apiKeyLabel
            // 
            this.apiKeyLabel.AutoSize = true;
            this.apiKeyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.apiKeyLabel.Location = new System.Drawing.Point(0, 10);
            this.apiKeyLabel.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
            this.apiKeyLabel.Name = "apiKeyLabel";
            this.apiKeyLabel.Size = new System.Drawing.Size(50, 17);
            this.apiKeyLabel.TabIndex = 0;
            this.apiKeyLabel.Text = "API Key";
            // 
            // apiKeyBox
            // 
            this.apiKeyBox.Location = new System.Drawing.Point(54, 6);
            this.apiKeyBox.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.apiKeyBox.Name = "apiKeyBox";
            this.apiKeyBox.Size = new System.Drawing.Size(276, 25);
            this.apiKeyBox.TabIndex = 1;
            this.apiKeyBox.UseSystemPasswordChar = true;
            // 
            // showKeyToggle
            // 
            this.showKeyToggle.AutoSize = true;
            this.showKeyToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.showKeyToggle.Location = new System.Drawing.Point(338, 8);
            this.showKeyToggle.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this.showKeyToggle.Name = "showKeyToggle";
            this.showKeyToggle.Size = new System.Drawing.Size(50, 21);
            this.showKeyToggle.TabIndex = 2;
            this.showKeyToggle.Text = "显示";
            this.showKeyToggle.UseVisualStyleBackColor = true;
            this.showKeyToggle.CheckedChanged += new System.EventHandler(this.ShowKeyToggle_CheckedChanged);
            // 
            // runAiButton
            // 
            this.runAiButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.runAiButton.BorderColor = System.Drawing.Color.Transparent;
            this.runAiButton.BorderThickness = 0F;
            this.runAiButton.CornerRadius = 6;
            this.runAiButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.runAiButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.runAiButton.ForeColor = System.Drawing.Color.White;
            this.runAiButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.runAiButton.Location = new System.Drawing.Point(402, 4);
            this.runAiButton.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.runAiButton.Name = "runAiButton";
            this.runAiButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.runAiButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.runAiButton.Size = new System.Drawing.Size(112, 29);
            this.runAiButton.TabIndex = 3;
            this.runAiButton.Text = "开始 AI 解析";
            this.runAiButton.Click += new System.EventHandler(this.RunAiButton_Click);
            // 
            // apiStatusLabel
            // 
            this.apiStatusLabel.AutoEllipsis = true;
            this.apiStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.apiStatusLabel.Location = new System.Drawing.Point(526, 8);
            this.apiStatusLabel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.apiStatusLabel.Name = "apiStatusLabel";
            this.apiStatusLabel.Size = new System.Drawing.Size(304, 22);
            this.apiStatusLabel.TabIndex = 4;
            this.apiStatusLabel.Text = "Key 使用 Windows DPAPI 本地加密保存";
            this.apiStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // manualModeTabPage
            // 
            this.manualModeTabPage.BackColor = System.Drawing.Color.White;
            this.manualModeTabPage.Controls.Add(this.manualLayout);
            this.manualModeTabPage.Location = new System.Drawing.Point(4, 25);
            this.manualModeTabPage.Name = "manualModeTabPage";
            this.manualModeTabPage.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this.manualModeTabPage.Size = new System.Drawing.Size(848, 87);
            this.manualModeTabPage.TabIndex = 1;
            this.manualModeTabPage.Text = "手动网页 AI（免 API 费用）";
            // 
            // manualLayout
            // 
            this.manualLayout.ColumnCount = 1;
            this.manualLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.manualLayout.Controls.Add(this.manualGuideLabel, 0, 0);
            this.manualLayout.Controls.Add(this.manualButtonsFlow, 0, 1);
            this.manualLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.manualLayout.Location = new System.Drawing.Point(10, 8);
            this.manualLayout.Name = "manualLayout";
            this.manualLayout.RowCount = 2;
            this.manualLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.manualLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.manualLayout.Size = new System.Drawing.Size(828, 73);
            this.manualLayout.TabIndex = 0;
            // 
            // manualGuideLabel
            // 
            this.manualGuideLabel.AutoSize = true;
            this.manualGuideLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.manualGuideLabel.Location = new System.Drawing.Point(0, 2);
            this.manualGuideLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.manualGuideLabel.Name = "manualGuideLabel";
            this.manualGuideLabel.Size = new System.Drawing.Size(580, 17);
            this.manualGuideLabel.TabIndex = 0;
            this.manualGuideLabel.Text = "1. 左侧导入文档/粘贴内容  →  2. 复制提示词发给网页 AI（优先输出 .json 文件下载）  →  3. 点“导入 AI 文件”或“从剪贴板解析”";
            // 
            // manualButtonsFlow
            // 
            this.manualButtonsFlow.Controls.Add(this.copyPromptButton);
            this.manualButtonsFlow.Controls.Add(this.copySystemOnlyButton);
            this.manualButtonsFlow.Controls.Add(this.importAiFileButton);
            this.manualButtonsFlow.Controls.Add(this.pasteJsonButton);
            this.manualButtonsFlow.Controls.Add(this.manualStatusLabel);
            this.manualButtonsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.manualButtonsFlow.Location = new System.Drawing.Point(0, 26);
            this.manualButtonsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.manualButtonsFlow.Name = "manualButtonsFlow";
            this.manualButtonsFlow.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.manualButtonsFlow.Size = new System.Drawing.Size(828, 47);
            this.manualButtonsFlow.TabIndex = 1;
            this.manualButtonsFlow.WrapContents = false;
            // 
            // copyPromptButton
            // 
            this.copyPromptButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.copyPromptButton.BorderColor = System.Drawing.Color.Transparent;
            this.copyPromptButton.BorderThickness = 0F;
            this.copyPromptButton.CornerRadius = 6;
            this.copyPromptButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.copyPromptButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.copyPromptButton.ForeColor = System.Drawing.Color.White;
            this.copyPromptButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.copyPromptButton.Location = new System.Drawing.Point(0, 6);
            this.copyPromptButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.copyPromptButton.Name = "copyPromptButton";
            this.copyPromptButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.copyPromptButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.copyPromptButton.Size = new System.Drawing.Size(152, 30);
            this.copyPromptButton.TabIndex = 0;
            this.copyPromptButton.Text = "复制提示词 + 协议内容";
            this.copyPromptButton.Click += new System.EventHandler(this.CopyPromptButton_Click);
            // 
            // copySystemOnlyButton
            // 
            this.copySystemOnlyButton.BackColor = System.Drawing.Color.White;
            this.copySystemOnlyButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.copySystemOnlyButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.copySystemOnlyButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.copySystemOnlyButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.copySystemOnlyButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.copySystemOnlyButton.Location = new System.Drawing.Point(160, 6);
            this.copySystemOnlyButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.copySystemOnlyButton.Name = "copySystemOnlyButton";
            this.copySystemOnlyButton.NormalBackColor = System.Drawing.Color.White;
            this.copySystemOnlyButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.copySystemOnlyButton.Size = new System.Drawing.Size(104, 30);
            this.copySystemOnlyButton.TabIndex = 1;
            this.copySystemOnlyButton.Text = "仅复制提示词";
            this.copySystemOnlyButton.Click += new System.EventHandler(this.CopySystemOnlyButton_Click);
            // 
            // importAiFileButton
            // 
            this.importAiFileButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.importAiFileButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.importAiFileButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.importAiFileButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.importAiFileButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.importAiFileButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.importAiFileButton.Location = new System.Drawing.Point(272, 6);
            this.importAiFileButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.importAiFileButton.Name = "importAiFileButton";
            this.importAiFileButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.importAiFileButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.importAiFileButton.Size = new System.Drawing.Size(116, 30);
            this.importAiFileButton.TabIndex = 2;
            this.importAiFileButton.Text = "导入 AI 文件";
            this.importAiFileButton.Click += new System.EventHandler(this.ImportAiFileButton_Click);
            // 
            // pasteJsonButton
            // 
            this.pasteJsonButton.BackColor = System.Drawing.Color.White;
            this.pasteJsonButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pasteJsonButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pasteJsonButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.pasteJsonButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.pasteJsonButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pasteJsonButton.Location = new System.Drawing.Point(396, 6);
            this.pasteJsonButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pasteJsonButton.Name = "pasteJsonButton";
            this.pasteJsonButton.NormalBackColor = System.Drawing.Color.White;
            this.pasteJsonButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pasteJsonButton.Size = new System.Drawing.Size(116, 30);
            this.pasteJsonButton.TabIndex = 3;
            this.pasteJsonButton.Text = "从剪贴板解析";
            this.pasteJsonButton.Click += new System.EventHandler(this.PasteJsonButton_Click);
            // 
            // manualStatusLabel
            // 
            this.manualStatusLabel.AutoEllipsis = true;
            this.manualStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.manualStatusLabel.Location = new System.Drawing.Point(522, 11);
            this.manualStatusLabel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.manualStatusLabel.Name = "manualStatusLabel";
            this.manualStatusLabel.Size = new System.Drawing.Size(304, 22);
            this.manualStatusLabel.TabIndex = 4;
            this.manualStatusLabel.Text = "下载 AI 生成的 .json 文件后直接导入即可";
            this.manualStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bodySplit
            // 
            this.bodySplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodySplit.Location = new System.Drawing.Point(12, 134);
            this.bodySplit.Margin = new System.Windows.Forms.Padding(0);
            this.bodySplit.Name = "bodySplit";
            // 
            // bodySplit.Panel1
            // 
            this.bodySplit.Panel1.Controls.Add(this.inputCard);
            this.bodySplit.Panel1MinSize = 300;
            // 
            // bodySplit.Panel2
            // 
            this.bodySplit.Panel2.Controls.Add(this.previewCard);
            this.bodySplit.Panel2MinSize = 320;
            this.bodySplit.Size = new System.Drawing.Size(856, 482);
            this.bodySplit.SplitterDistance = 420;
            this.bodySplit.SplitterWidth = 8;
            this.bodySplit.TabIndex = 1;
            // 
            // inputCard
            // 
            this.inputCard.BackColor = System.Drawing.Color.White;
            this.inputCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(238)))));
            this.inputCard.Controls.Add(this.inputLayout);
            this.inputCard.CornerRadius = 8;
            this.inputCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputCard.FillColor = System.Drawing.Color.White;
            this.inputCard.Location = new System.Drawing.Point(0, 0);
            this.inputCard.Name = "inputCard";
            this.inputCard.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.inputCard.Size = new System.Drawing.Size(420, 482);
            this.inputCard.TabIndex = 0;
            // 
            // inputLayout
            // 
            this.inputLayout.ColumnCount = 1;
            this.inputLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inputLayout.Controls.Add(this.inputHeaderLabel, 0, 0);
            this.inputLayout.Controls.Add(this.inputToolbar, 0, 1);
            this.inputLayout.Controls.Add(this.imagesBarLayout, 0, 2);
            this.inputLayout.Controls.Add(this.sourceTextHost, 0, 3);
            this.inputLayout.Controls.Add(this.hintBarLayout, 0, 4);
            this.inputLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputLayout.Location = new System.Drawing.Point(10, 8);
            this.inputLayout.Name = "inputLayout";
            this.inputLayout.RowCount = 5;
            this.inputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.inputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.inputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.inputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.inputLayout.Size = new System.Drawing.Size(400, 466);
            this.inputLayout.TabIndex = 0;
            // 
            // inputHeaderLabel
            // 
            this.inputHeaderLabel.AutoSize = true;
            this.inputHeaderLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.inputHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.inputHeaderLabel.Location = new System.Drawing.Point(0, 2);
            this.inputHeaderLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.inputHeaderLabel.Name = "inputHeaderLabel";
            this.inputHeaderLabel.Size = new System.Drawing.Size(272, 18);
            this.inputHeaderLabel.TabIndex = 0;
            this.inputHeaderLabel.Text = "协议输入（Excel / Word / CSV / 文本 / 截图）";
            // 
            // inputToolbar
            // 
            this.inputToolbar.Controls.Add(this.importDocButton);
            this.inputToolbar.Controls.Add(this.addImageButton);
            this.inputToolbar.Controls.Add(this.pasteImageButton);
            this.inputToolbar.Controls.Add(this.clearInputButton);
            this.inputToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputToolbar.Location = new System.Drawing.Point(0, 24);
            this.inputToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.inputToolbar.Name = "inputToolbar";
            this.inputToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.inputToolbar.Size = new System.Drawing.Size(400, 34);
            this.inputToolbar.TabIndex = 1;
            this.inputToolbar.WrapContents = false;
            // 
            // importDocButton
            // 
            this.importDocButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.importDocButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.importDocButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.importDocButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.importDocButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.importDocButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.importDocButton.Location = new System.Drawing.Point(0, 4);
            this.importDocButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.importDocButton.Name = "importDocButton";
            this.importDocButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.importDocButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.importDocButton.Size = new System.Drawing.Size(86, 26);
            this.importDocButton.TabIndex = 0;
            this.importDocButton.Text = "+ 导入文档";
            this.importDocButton.Click += new System.EventHandler(this.ImportDocButton_Click);
            // 
            // addImageButton
            // 
            this.addImageButton.BackColor = System.Drawing.Color.White;
            this.addImageButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.addImageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addImageButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.addImageButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.addImageButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.addImageButton.Location = new System.Drawing.Point(92, 4);
            this.addImageButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.addImageButton.Name = "addImageButton";
            this.addImageButton.NormalBackColor = System.Drawing.Color.White;
            this.addImageButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.addImageButton.Size = new System.Drawing.Size(86, 26);
            this.addImageButton.TabIndex = 1;
            this.addImageButton.Text = "+ 添加截图";
            this.addImageButton.Click += new System.EventHandler(this.AddImageButton_Click);
            // 
            // pasteImageButton
            // 
            this.pasteImageButton.BackColor = System.Drawing.Color.White;
            this.pasteImageButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pasteImageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pasteImageButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.pasteImageButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.pasteImageButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pasteImageButton.Location = new System.Drawing.Point(184, 4);
            this.pasteImageButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pasteImageButton.Name = "pasteImageButton";
            this.pasteImageButton.NormalBackColor = System.Drawing.Color.White;
            this.pasteImageButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pasteImageButton.Size = new System.Drawing.Size(74, 26);
            this.pasteImageButton.TabIndex = 2;
            this.pasteImageButton.Text = "粘贴截图";
            this.pasteImageButton.Click += new System.EventHandler(this.PasteImageButton_Click);
            // 
            // clearInputButton
            // 
            this.clearInputButton.BackColor = System.Drawing.Color.White;
            this.clearInputButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.clearInputButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearInputButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.clearInputButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.clearInputButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.clearInputButton.Location = new System.Drawing.Point(264, 4);
            this.clearInputButton.Margin = new System.Windows.Forms.Padding(0);
            this.clearInputButton.Name = "clearInputButton";
            this.clearInputButton.NormalBackColor = System.Drawing.Color.White;
            this.clearInputButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.clearInputButton.Size = new System.Drawing.Size(52, 26);
            this.clearInputButton.TabIndex = 3;
            this.clearInputButton.Text = "清空";
            this.clearInputButton.Click += new System.EventHandler(this.ClearInputButton_Click);
            // 
            // imagesBarLayout
            // 
            this.imagesBarLayout.ColumnCount = 2;
            this.imagesBarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.imagesBarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.imagesBarLayout.Controls.Add(this.imagesListBox, 0, 0);
            this.imagesBarLayout.Controls.Add(this.removeImageButton, 1, 0);
            this.imagesBarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imagesBarLayout.Location = new System.Drawing.Point(0, 58);
            this.imagesBarLayout.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.imagesBarLayout.Name = "imagesBarLayout";
            this.imagesBarLayout.RowCount = 1;
            this.imagesBarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.imagesBarLayout.Size = new System.Drawing.Size(400, 46);
            this.imagesBarLayout.TabIndex = 2;
            // 
            // imagesListBox
            // 
            this.imagesListBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.imagesListBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imagesListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imagesListBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.imagesListBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.imagesListBox.FormattingEnabled = true;
            this.imagesListBox.ItemHeight = 16;
            this.imagesListBox.Location = new System.Drawing.Point(0, 0);
            this.imagesListBox.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.imagesListBox.Name = "imagesListBox";
            this.imagesListBox.Size = new System.Drawing.Size(318, 46);
            this.imagesListBox.TabIndex = 0;
            // 
            // removeImageButton
            // 
            this.removeImageButton.BackColor = System.Drawing.Color.White;
            this.removeImageButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.removeImageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removeImageButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.removeImageButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.removeImageButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.removeImageButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.removeImageButton.Location = new System.Drawing.Point(324, 9);
            this.removeImageButton.Margin = new System.Windows.Forms.Padding(0, 9, 0, 9);
            this.removeImageButton.Name = "removeImageButton";
            this.removeImageButton.NormalBackColor = System.Drawing.Color.White;
            this.removeImageButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.removeImageButton.Size = new System.Drawing.Size(76, 28);
            this.removeImageButton.TabIndex = 1;
            this.removeImageButton.Text = "移除截图";
            this.removeImageButton.Click += new System.EventHandler(this.RemoveImageButton_Click);
            // 
            // sourceTextHost
            // 
            this.sourceTextHost.BackColor = System.Drawing.Color.White;
            this.sourceTextHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.sourceTextHost.Controls.Add(this.sourceTextBox);
            this.sourceTextHost.CornerRadius = 6;
            this.sourceTextHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sourceTextHost.FillColor = System.Drawing.Color.White;
            this.sourceTextHost.Location = new System.Drawing.Point(0, 112);
            this.sourceTextHost.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.sourceTextHost.Name = "sourceTextHost";
            this.sourceTextHost.Padding = new System.Windows.Forms.Padding(6);
            this.sourceTextHost.Size = new System.Drawing.Size(400, 318);
            this.sourceTextHost.TabIndex = 3;
            // 
            // sourceTextBox
            // 
            this.sourceTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sourceTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sourceTextBox.Font = new System.Drawing.Font("Consolas", 8.75F);
            this.sourceTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.sourceTextBox.Location = new System.Drawing.Point(6, 6);
            this.sourceTextBox.MaxLength = 200000;
            this.sourceTextBox.Multiline = true;
            this.sourceTextBox.Name = "sourceTextBox";
            this.sourceTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.sourceTextBox.Size = new System.Drawing.Size(388, 306);
            this.sourceTextBox.TabIndex = 0;
            this.sourceTextBox.WordWrap = false;
            // 
            // hintBarLayout
            // 
            this.hintBarLayout.ColumnCount = 2;
            this.hintBarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.hintBarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.hintBarLayout.Controls.Add(this.extraHintLabel, 0, 0);
            this.hintBarLayout.Controls.Add(this.extraHintBox, 1, 0);
            this.hintBarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintBarLayout.Location = new System.Drawing.Point(0, 434);
            this.hintBarLayout.Margin = new System.Windows.Forms.Padding(0);
            this.hintBarLayout.Name = "hintBarLayout";
            this.hintBarLayout.RowCount = 1;
            this.hintBarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.hintBarLayout.Size = new System.Drawing.Size(400, 32);
            this.hintBarLayout.TabIndex = 4;
            // 
            // extraHintLabel
            // 
            this.extraHintLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.extraHintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.extraHintLabel.Location = new System.Drawing.Point(0, 0);
            this.extraHintLabel.Margin = new System.Windows.Forms.Padding(0);
            this.extraHintLabel.Name = "extraHintLabel";
            this.extraHintLabel.Size = new System.Drawing.Size(58, 32);
            this.extraHintLabel.TabIndex = 0;
            this.extraHintLabel.Text = "补充说明";
            this.extraHintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // extraHintBox
            // 
            this.extraHintBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.extraHintBox.Location = new System.Drawing.Point(58, 4);
            this.extraHintBox.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.extraHintBox.Name = "extraHintBox";
            this.extraHintBox.Size = new System.Drawing.Size(342, 25);
            this.extraHintBox.TabIndex = 1;
            // 
            // previewCard
            // 
            this.previewCard.BackColor = System.Drawing.Color.White;
            this.previewCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(238)))));
            this.previewCard.Controls.Add(this.previewTabControl);
            this.previewCard.CornerRadius = 8;
            this.previewCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewCard.FillColor = System.Drawing.Color.White;
            this.previewCard.Location = new System.Drawing.Point(0, 0);
            this.previewCard.Name = "previewCard";
            this.previewCard.Padding = new System.Windows.Forms.Padding(8);
            this.previewCard.Size = new System.Drawing.Size(428, 482);
            this.previewCard.TabIndex = 0;
            // 
            // previewTabControl
            // 
            this.previewTabControl.Controls.Add(this.previewRulesTabPage);
            this.previewTabControl.Controls.Add(this.previewJsonTabPage);
            this.previewTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewTabControl.Location = new System.Drawing.Point(8, 8);
            this.previewTabControl.Name = "previewTabControl";
            this.previewTabControl.SelectedIndex = 0;
            this.previewTabControl.Size = new System.Drawing.Size(412, 466);
            this.previewTabControl.TabIndex = 0;
            // 
            // previewRulesTabPage
            // 
            this.previewRulesTabPage.BackColor = System.Drawing.Color.White;
            this.previewRulesTabPage.Controls.Add(this.previewRulesLayout);
            this.previewRulesTabPage.Location = new System.Drawing.Point(4, 25);
            this.previewRulesTabPage.Name = "previewRulesTabPage";
            this.previewRulesTabPage.Padding = new System.Windows.Forms.Padding(4);
            this.previewRulesTabPage.Size = new System.Drawing.Size(404, 437);
            this.previewRulesTabPage.TabIndex = 0;
            this.previewRulesTabPage.Text = "规则预览";
            // 
            // previewRulesLayout
            // 
            this.previewRulesLayout.ColumnCount = 1;
            this.previewRulesLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.previewRulesLayout.Controls.Add(this.previewRulesGridHost, 0, 0);
            this.previewRulesLayout.Controls.Add(this.previewFieldsHost, 0, 1);
            this.previewRulesLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewRulesLayout.Location = new System.Drawing.Point(4, 4);
            this.previewRulesLayout.Name = "previewRulesLayout";
            this.previewRulesLayout.RowCount = 2;
            this.previewRulesLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.previewRulesLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.previewRulesLayout.Size = new System.Drawing.Size(396, 429);
            this.previewRulesLayout.TabIndex = 0;
            // 
            // previewRulesGridHost
            // 
            this.previewRulesGridHost.BackColor = System.Drawing.Color.White;
            this.previewRulesGridHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.previewRulesGridHost.Controls.Add(this.previewRulesGrid);
            this.previewRulesGridHost.CornerRadius = 6;
            this.previewRulesGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewRulesGridHost.FillColor = System.Drawing.Color.White;
            this.previewRulesGridHost.Location = new System.Drawing.Point(0, 0);
            this.previewRulesGridHost.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.previewRulesGridHost.Name = "previewRulesGridHost";
            this.previewRulesGridHost.Padding = new System.Windows.Forms.Padding(3);
            this.previewRulesGridHost.Size = new System.Drawing.Size(396, 275);
            this.previewRulesGridHost.TabIndex = 0;
            // 
            // previewRulesGrid
            // 
            this.previewRulesGrid.AllowUserToAddRows = false;
            this.previewRulesGrid.AllowUserToDeleteRows = false;
            this.previewRulesGrid.AllowUserToResizeRows = false;
            this.previewRulesGrid.BackgroundColor = System.Drawing.Color.White;
            this.previewRulesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.previewRulesGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.previewRulesGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.previewRulesGrid.ColumnHeadersHeight = 28;
            this.previewRulesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.prevNameColumn,
            this.prevDirColumn,
            this.prevPatternColumn,
            this.prevLenColumn,
            this.prevChecksumColumn,
            this.prevFieldCountColumn});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.SystemColors.Window;
            cellStyle.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            cellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.previewRulesGrid.DefaultCellStyle = cellStyle;
            this.previewRulesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewRulesGrid.EnableHeadersVisualStyles = false;
            this.previewRulesGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.previewRulesGrid.Location = new System.Drawing.Point(3, 3);
            this.previewRulesGrid.MultiSelect = false;
            this.previewRulesGrid.Name = "previewRulesGrid";
            this.previewRulesGrid.ReadOnly = true;
            this.previewRulesGrid.RowHeadersVisible = false;
            this.previewRulesGrid.RowTemplate.Height = 24;
            this.previewRulesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.previewRulesGrid.Size = new System.Drawing.Size(390, 269);
            this.previewRulesGrid.TabIndex = 0;
            this.previewRulesGrid.SelectionChanged += new System.EventHandler(this.PreviewRulesGrid_SelectionChanged);
            // 
            // prevNameColumn
            // 
            this.prevNameColumn.HeaderText = "协议名";
            this.prevNameColumn.Name = "prevNameColumn";
            this.prevNameColumn.ReadOnly = true;
            this.prevNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.prevNameColumn.Width = 76;
            // 
            // prevDirColumn
            // 
            this.prevDirColumn.HeaderText = "方向";
            this.prevDirColumn.Name = "prevDirColumn";
            this.prevDirColumn.ReadOnly = true;
            this.prevDirColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.prevDirColumn.Width = 44;
            // 
            // prevPatternColumn
            // 
            this.prevPatternColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.prevPatternColumn.HeaderText = "特征HEX";
            this.prevPatternColumn.Name = "prevPatternColumn";
            this.prevPatternColumn.ReadOnly = true;
            this.prevPatternColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // prevLenColumn
            // 
            this.prevLenColumn.HeaderText = "帧长";
            this.prevLenColumn.Name = "prevLenColumn";
            this.prevLenColumn.ReadOnly = true;
            this.prevLenColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.prevLenColumn.Width = 44;
            // 
            // prevChecksumColumn
            // 
            this.prevChecksumColumn.HeaderText = "校验";
            this.prevChecksumColumn.Name = "prevChecksumColumn";
            this.prevChecksumColumn.ReadOnly = true;
            this.prevChecksumColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.prevChecksumColumn.Width = 74;
            // 
            // prevFieldCountColumn
            // 
            this.prevFieldCountColumn.HeaderText = "字段";
            this.prevFieldCountColumn.Name = "prevFieldCountColumn";
            this.prevFieldCountColumn.ReadOnly = true;
            this.prevFieldCountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.prevFieldCountColumn.Width = 44;
            // 
            // previewFieldsHost
            // 
            this.previewFieldsHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.previewFieldsHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(238)))));
            this.previewFieldsHost.Controls.Add(this.previewFieldsBox);
            this.previewFieldsHost.CornerRadius = 6;
            this.previewFieldsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewFieldsHost.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.previewFieldsHost.Location = new System.Drawing.Point(0, 281);
            this.previewFieldsHost.Margin = new System.Windows.Forms.Padding(0);
            this.previewFieldsHost.Name = "previewFieldsHost";
            this.previewFieldsHost.Padding = new System.Windows.Forms.Padding(6);
            this.previewFieldsHost.Size = new System.Drawing.Size(396, 148);
            this.previewFieldsHost.TabIndex = 1;
            // 
            // previewFieldsBox
            // 
            this.previewFieldsBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.previewFieldsBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.previewFieldsBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewFieldsBox.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.previewFieldsBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.previewFieldsBox.Location = new System.Drawing.Point(6, 6);
            this.previewFieldsBox.Multiline = true;
            this.previewFieldsBox.Name = "previewFieldsBox";
            this.previewFieldsBox.ReadOnly = true;
            this.previewFieldsBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.previewFieldsBox.Size = new System.Drawing.Size(384, 136);
            this.previewFieldsBox.TabIndex = 0;
            // 
            // previewJsonTabPage
            // 
            this.previewJsonTabPage.BackColor = System.Drawing.Color.White;
            this.previewJsonTabPage.Controls.Add(this.previewJsonLayout);
            this.previewJsonTabPage.Location = new System.Drawing.Point(4, 25);
            this.previewJsonTabPage.Name = "previewJsonTabPage";
            this.previewJsonTabPage.Padding = new System.Windows.Forms.Padding(4);
            this.previewJsonTabPage.Size = new System.Drawing.Size(404, 437);
            this.previewJsonTabPage.TabIndex = 1;
            this.previewJsonTabPage.Text = "原始 JSON";
            // 
            // previewJsonLayout
            // 
            this.previewJsonLayout.ColumnCount = 1;
            this.previewJsonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.previewJsonLayout.Controls.Add(this.rawJsonHost, 0, 0);
            this.previewJsonLayout.Controls.Add(this.jsonButtonsFlow, 0, 1);
            this.previewJsonLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewJsonLayout.Location = new System.Drawing.Point(4, 4);
            this.previewJsonLayout.Name = "previewJsonLayout";
            this.previewJsonLayout.RowCount = 2;
            this.previewJsonLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.previewJsonLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.previewJsonLayout.Size = new System.Drawing.Size(396, 429);
            this.previewJsonLayout.TabIndex = 0;
            // 
            // rawJsonHost
            // 
            this.rawJsonHost.BackColor = System.Drawing.Color.White;
            this.rawJsonHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.rawJsonHost.Controls.Add(this.rawJsonBox);
            this.rawJsonHost.CornerRadius = 6;
            this.rawJsonHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rawJsonHost.FillColor = System.Drawing.Color.White;
            this.rawJsonHost.Location = new System.Drawing.Point(0, 0);
            this.rawJsonHost.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.rawJsonHost.Name = "rawJsonHost";
            this.rawJsonHost.Padding = new System.Windows.Forms.Padding(6);
            this.rawJsonHost.Size = new System.Drawing.Size(396, 389);
            this.rawJsonHost.TabIndex = 0;
            // 
            // rawJsonBox
            // 
            this.rawJsonBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rawJsonBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rawJsonBox.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.rawJsonBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rawJsonBox.Location = new System.Drawing.Point(6, 6);
            this.rawJsonBox.MaxLength = 500000;
            this.rawJsonBox.Multiline = true;
            this.rawJsonBox.Name = "rawJsonBox";
            this.rawJsonBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.rawJsonBox.Size = new System.Drawing.Size(384, 377);
            this.rawJsonBox.TabIndex = 0;
            this.rawJsonBox.WordWrap = false;
            // 
            // jsonButtonsFlow
            // 
            this.jsonButtonsFlow.Controls.Add(this.parseRawJsonButton);
            this.jsonButtonsFlow.Controls.Add(this.jsonHintLabel);
            this.jsonButtonsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.jsonButtonsFlow.Location = new System.Drawing.Point(0, 393);
            this.jsonButtonsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.jsonButtonsFlow.Name = "jsonButtonsFlow";
            this.jsonButtonsFlow.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.jsonButtonsFlow.Size = new System.Drawing.Size(396, 36);
            this.jsonButtonsFlow.TabIndex = 1;
            this.jsonButtonsFlow.WrapContents = false;
            // 
            // parseRawJsonButton
            // 
            this.parseRawJsonButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.parseRawJsonButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.parseRawJsonButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.parseRawJsonButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.parseRawJsonButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.parseRawJsonButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.parseRawJsonButton.Location = new System.Drawing.Point(0, 4);
            this.parseRawJsonButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.parseRawJsonButton.Name = "parseRawJsonButton";
            this.parseRawJsonButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.parseRawJsonButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.parseRawJsonButton.Size = new System.Drawing.Size(114, 27);
            this.parseRawJsonButton.TabIndex = 0;
            this.parseRawJsonButton.Text = "解析上方 JSON";
            this.parseRawJsonButton.Click += new System.EventHandler(this.ParseRawJsonButton_Click);
            // 
            // jsonHintLabel
            // 
            this.jsonHintLabel.AutoSize = true;
            this.jsonHintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.jsonHintLabel.Location = new System.Drawing.Point(124, 9);
            this.jsonHintLabel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.jsonHintLabel.Name = "jsonHintLabel";
            this.jsonHintLabel.Size = new System.Drawing.Size(176, 17);
            this.jsonHintLabel.TabIndex = 1;
            this.jsonHintLabel.Text = "可直接粘贴或微调 JSON 后解析";
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.footerPanel.Controls.Add(this.footerLeftFlow);
            this.footerPanel.Controls.Add(this.footerRightFlow);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerPanel.Location = new System.Drawing.Point(12, 616);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.footerPanel.Size = new System.Drawing.Size(856, 46);
            this.footerPanel.TabIndex = 2;
            // 
            // footerLeftFlow
            // 
            this.footerLeftFlow.AutoSize = true;
            this.footerLeftFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.footerLeftFlow.Controls.Add(this.appendModeRadio);
            this.footerLeftFlow.Controls.Add(this.replaceModeRadio);
            this.footerLeftFlow.Controls.Add(this.summaryLabel);
            this.footerLeftFlow.Dock = System.Windows.Forms.DockStyle.Left;
            this.footerLeftFlow.Location = new System.Drawing.Point(0, 8);
            this.footerLeftFlow.Name = "footerLeftFlow";
            this.footerLeftFlow.Padding = new System.Windows.Forms.Padding(2, 6, 0, 0);
            this.footerLeftFlow.Size = new System.Drawing.Size(376, 38);
            this.footerLeftFlow.TabIndex = 0;
            this.footerLeftFlow.WrapContents = false;
            // 
            // appendModeRadio
            // 
            this.appendModeRadio.AutoSize = true;
            this.appendModeRadio.Checked = true;
            this.appendModeRadio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.appendModeRadio.Location = new System.Drawing.Point(2, 6);
            this.appendModeRadio.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.appendModeRadio.Name = "appendModeRadio";
            this.appendModeRadio.Size = new System.Drawing.Size(122, 21);
            this.appendModeRadio.TabIndex = 0;
            this.appendModeRadio.TabStop = true;
            this.appendModeRadio.Text = "追加到现有协议表";
            this.appendModeRadio.UseVisualStyleBackColor = true;
            // 
            // replaceModeRadio
            // 
            this.replaceModeRadio.AutoSize = true;
            this.replaceModeRadio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.replaceModeRadio.Location = new System.Drawing.Point(136, 6);
            this.replaceModeRadio.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.replaceModeRadio.Name = "replaceModeRadio";
            this.replaceModeRadio.Size = new System.Drawing.Size(110, 21);
            this.replaceModeRadio.TabIndex = 1;
            this.replaceModeRadio.Text = "替换现有协议表";
            this.replaceModeRadio.UseVisualStyleBackColor = true;
            // 
            // summaryLabel
            // 
            this.summaryLabel.AutoSize = true;
            this.summaryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.summaryLabel.Location = new System.Drawing.Point(260, 8);
            this.summaryLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(80, 17);
            this.summaryLabel.TabIndex = 2;
            this.summaryLabel.Text = "尚未解析规则";
            // 
            // footerRightFlow
            // 
            this.footerRightFlow.AutoSize = true;
            this.footerRightFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.footerRightFlow.Controls.Add(this.confirmImportButton);
            this.footerRightFlow.Controls.Add(this.cancelButton);
            this.footerRightFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.footerRightFlow.Location = new System.Drawing.Point(674, 8);
            this.footerRightFlow.Name = "footerRightFlow";
            this.footerRightFlow.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.footerRightFlow.Size = new System.Drawing.Size(182, 38);
            this.footerRightFlow.TabIndex = 1;
            this.footerRightFlow.WrapContents = false;
            // 
            // confirmImportButton
            // 
            this.confirmImportButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.confirmImportButton.BorderColor = System.Drawing.Color.Transparent;
            this.confirmImportButton.BorderThickness = 0F;
            this.confirmImportButton.CornerRadius = 6;
            this.confirmImportButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.confirmImportButton.Enabled = false;
            this.confirmImportButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.confirmImportButton.ForeColor = System.Drawing.Color.White;
            this.confirmImportButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.confirmImportButton.Location = new System.Drawing.Point(0, 2);
            this.confirmImportButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.confirmImportButton.Name = "confirmImportButton";
            this.confirmImportButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.confirmImportButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.confirmImportButton.Size = new System.Drawing.Size(102, 32);
            this.confirmImportButton.TabIndex = 0;
            this.confirmImportButton.Text = "确认导入";
            this.confirmImportButton.Click += new System.EventHandler(this.ConfirmImportButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.Color.White;
            this.cancelButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cancelButton.CornerRadius = 6;
            this.cancelButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.cancelButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.cancelButton.Location = new System.Drawing.Point(110, 2);
            this.cancelButton.Margin = new System.Windows.Forms.Padding(0);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.NormalBackColor = System.Drawing.Color.White;
            this.cancelButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cancelButton.Size = new System.Drawing.Size(72, 32);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "关闭";
            this.cancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // AiProtocolImportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(880, 670);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(780, 580);
            this.Name = "AiProtocolImportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AI 智能导入协议表";
            this.mainLayout.ResumeLayout(false);
            this.modeTabControl.ResumeLayout(false);
            this.apiModeTabPage.ResumeLayout(false);
            this.apiLayout.ResumeLayout(false);
            this.apiRow1Flow.ResumeLayout(false);
            this.apiRow1Flow.PerformLayout();
            this.apiRow2Flow.ResumeLayout(false);
            this.apiRow2Flow.PerformLayout();
            this.manualModeTabPage.ResumeLayout(false);
            this.manualLayout.ResumeLayout(false);
            this.manualLayout.PerformLayout();
            this.manualButtonsFlow.ResumeLayout(false);
            this.manualButtonsFlow.PerformLayout();
            this.bodySplit.Panel1.ResumeLayout(false);
            this.bodySplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bodySplit)).EndInit();
            this.bodySplit.ResumeLayout(false);
            this.inputCard.ResumeLayout(false);
            this.inputLayout.ResumeLayout(false);
            this.inputLayout.PerformLayout();
            this.inputToolbar.ResumeLayout(false);
            this.imagesBarLayout.ResumeLayout(false);
            this.sourceTextHost.ResumeLayout(false);
            this.sourceTextHost.PerformLayout();
            this.hintBarLayout.ResumeLayout(false);
            this.hintBarLayout.PerformLayout();
            this.previewCard.ResumeLayout(false);
            this.previewTabControl.ResumeLayout(false);
            this.previewRulesTabPage.ResumeLayout(false);
            this.previewRulesLayout.ResumeLayout(false);
            this.previewRulesGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewRulesGrid)).EndInit();
            this.previewFieldsHost.ResumeLayout(false);
            this.previewFieldsHost.PerformLayout();
            this.previewJsonTabPage.ResumeLayout(false);
            this.previewJsonLayout.ResumeLayout(false);
            this.rawJsonHost.ResumeLayout(false);
            this.rawJsonHost.PerformLayout();
            this.jsonButtonsFlow.ResumeLayout(false);
            this.jsonButtonsFlow.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.footerLeftFlow.ResumeLayout(false);
            this.footerLeftFlow.PerformLayout();
            this.footerRightFlow.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.TabControl modeTabControl;
        private System.Windows.Forms.TabPage apiModeTabPage;
        private System.Windows.Forms.TableLayoutPanel apiLayout;
        private System.Windows.Forms.FlowLayoutPanel apiRow1Flow;
        private System.Windows.Forms.Label providerLabel;
        private System.Windows.Forms.ComboBox providerSelector;
        private System.Windows.Forms.Label modelLabel;
        private System.Windows.Forms.TextBox modelBox;
        private System.Windows.Forms.Label baseUrlLabel;
        private System.Windows.Forms.TextBox baseUrlBox;
        private System.Windows.Forms.FlowLayoutPanel apiRow2Flow;
        private System.Windows.Forms.Label apiKeyLabel;
        private System.Windows.Forms.TextBox apiKeyBox;
        private System.Windows.Forms.CheckBox showKeyToggle;
        private SComAssistant.Controls.RoundedButton runAiButton;
        private System.Windows.Forms.Label apiStatusLabel;
        private System.Windows.Forms.TabPage manualModeTabPage;
        private System.Windows.Forms.TableLayoutPanel manualLayout;
        private System.Windows.Forms.Label manualGuideLabel;
        private System.Windows.Forms.FlowLayoutPanel manualButtonsFlow;
        private SComAssistant.Controls.RoundedButton copyPromptButton;
        private SComAssistant.Controls.RoundedButton copySystemOnlyButton;
        private SComAssistant.Controls.RoundedButton importAiFileButton;
        private SComAssistant.Controls.RoundedButton pasteJsonButton;
        private System.Windows.Forms.Label manualStatusLabel;
        private System.Windows.Forms.SplitContainer bodySplit;
        private SComAssistant.Controls.CardPanel inputCard;
        private System.Windows.Forms.TableLayoutPanel inputLayout;
        private System.Windows.Forms.Label inputHeaderLabel;
        private System.Windows.Forms.FlowLayoutPanel inputToolbar;
        private SComAssistant.Controls.RoundedButton importDocButton;
        private SComAssistant.Controls.RoundedButton addImageButton;
        private SComAssistant.Controls.RoundedButton pasteImageButton;
        private SComAssistant.Controls.RoundedButton clearInputButton;
        private System.Windows.Forms.TableLayoutPanel imagesBarLayout;
        private System.Windows.Forms.ListBox imagesListBox;
        private SComAssistant.Controls.RoundedButton removeImageButton;
        private SComAssistant.Controls.CardPanel sourceTextHost;
        private System.Windows.Forms.TextBox sourceTextBox;
        private System.Windows.Forms.TableLayoutPanel hintBarLayout;
        private System.Windows.Forms.Label extraHintLabel;
        private System.Windows.Forms.TextBox extraHintBox;
        private SComAssistant.Controls.CardPanel previewCard;
        private System.Windows.Forms.TabControl previewTabControl;
        private System.Windows.Forms.TabPage previewRulesTabPage;
        private System.Windows.Forms.TableLayoutPanel previewRulesLayout;
        private SComAssistant.Controls.CardPanel previewRulesGridHost;
        private System.Windows.Forms.DataGridView previewRulesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn prevNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prevDirColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prevPatternColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prevLenColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prevChecksumColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prevFieldCountColumn;
        private SComAssistant.Controls.CardPanel previewFieldsHost;
        private System.Windows.Forms.TextBox previewFieldsBox;
        private System.Windows.Forms.TabPage previewJsonTabPage;
        private System.Windows.Forms.TableLayoutPanel previewJsonLayout;
        private SComAssistant.Controls.CardPanel rawJsonHost;
        private System.Windows.Forms.TextBox rawJsonBox;
        private System.Windows.Forms.FlowLayoutPanel jsonButtonsFlow;
        private SComAssistant.Controls.RoundedButton parseRawJsonButton;
        private System.Windows.Forms.Label jsonHintLabel;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.FlowLayoutPanel footerLeftFlow;
        private System.Windows.Forms.RadioButton appendModeRadio;
        private System.Windows.Forms.RadioButton replaceModeRadio;
        private System.Windows.Forms.Label summaryLabel;
        private System.Windows.Forms.FlowLayoutPanel footerRightFlow;
        private SComAssistant.Controls.RoundedButton confirmImportButton;
        private SComAssistant.Controls.RoundedButton cancelButton;
    }
}
