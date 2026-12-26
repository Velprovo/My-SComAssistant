using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SComAssistant.Models
{
    [DataContract]
    public sealed class AutoReplyFrameConfig
    {
        [DataMember]
        public int DelayMilliseconds { get; set; }

        [DataMember]
        public string HexData { get; set; }

        public AutoReplyFrameConfig()
        {
            DelayMilliseconds = 100;
            HexData = string.Empty;
        }
    }

    [DataContract]
    public sealed class AutoReplyTemplateConfig
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public bool Enabled { get; set; }

        [DataMember]
        public string TriggerText { get; set; }

        [DataMember]
        public bool IsAscii { get; set; }

        [DataMember]
        public List<AutoReplyFrameConfig> Frames { get; set; }

        public AutoReplyTemplateConfig()
        {
            Name = string.Empty;
            Enabled = true;
            TriggerText = string.Empty;
            IsAscii = false;
            Frames = new List<AutoReplyFrameConfig>();
        }
    }

    [DataContract]
    public sealed class QuickCommandConfig
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public bool Enabled { get; set; }

        [DataMember]
        public bool IsHex { get; set; }

        [DataMember]
        public string Payload { get; set; }

        public QuickCommandConfig()
        {
            Name = string.Empty;
            Enabled = false;
            IsHex = false;
            Payload = string.Empty;
        }
    }

    [DataContract]
    public sealed class AppConfig
    {
        [DataMember]
        public string PortName { get; set; }

        [DataMember]
        public string BaudRate { get; set; }

        [DataMember]
        public string DataBits { get; set; }

        [DataMember]
        public string StopBits { get; set; }

        [DataMember]
        public int ParityIndex { get; set; }

        [DataMember]
        public bool UseRtsCts { get; set; }

        [DataMember]
        public bool DtrEnable { get; set; }

        [DataMember]
        public bool RtsEnable { get; set; }

        [DataMember]
        public bool HexReceive { get; set; }

        [DataMember]
        public bool ShowTimestamp { get; set; }

        [DataMember]
        public bool ShowTxEcho { get; set; }

        [DataMember]
        public bool WordWrap { get; set; }

        [DataMember]
        public string EncodingName { get; set; }

        [DataMember]
        public bool HexSend { get; set; }

        [DataMember]
        public int LineEndingIndex { get; set; }

        [DataMember]
        public int ChecksumModeIndex { get; set; }

        [DataMember]
        public int PlotMaxPoints { get; set; }

        [DataMember]
        public int TimerIntervalMs { get; set; }

        [DataMember]
        public int BatchIntervalMs { get; set; }

        [DataMember]
        public string LastSendText { get; set; }

        [DataMember]
        public List<string> SendHistory { get; set; }

        [DataMember]
        public int WindowWidth { get; set; }

        [DataMember]
        public int WindowHeight { get; set; }

        [DataMember]
        public bool ToolsExpanded { get; set; }

        [DataMember]
        public int ActiveToolsTabIndex { get; set; }

        [DataMember]
        public List<AutoReplyTemplateConfig> ReplyTemplates { get; set; }

        [DataMember]
        public List<QuickCommandConfig> QuickCommands { get; set; }

        [DataMember]
        public bool ProtocolEnabled { get; set; }

        [DataMember]
        public int ProtocolDisplayMode { get; set; }

        [DataMember]
        public List<ProtocolRuleConfig> ProtocolRules { get; set; }

        [DataMember]
        public string AiProviderPreset { get; set; }

        [DataMember]
        public string AiBaseUrl { get; set; }

        [DataMember]
        public string AiModel { get; set; }

        [DataMember]
        public string AiApiKeyProtected { get; set; }

        public AppConfig()
        {
            PortName = string.Empty;
            BaudRate = "115200";
            DataBits = "8";
            StopBits = "1";
            ParityIndex = 0;
            UseRtsCts = false;
            DtrEnable = false;
            RtsEnable = false;
            HexReceive = false;
            ShowTimestamp = true;
            ShowTxEcho = true;
            WordWrap = false;
            EncodingName = "UTF-8";
            HexSend = false;
            LineEndingIndex = 0;
            ChecksumModeIndex = 0;
            PlotMaxPoints = 500;
            TimerIntervalMs = 1000;
            BatchIntervalMs = 200;
            LastSendText = string.Empty;
            SendHistory = new List<string>();
            WindowWidth = 1180;
            WindowHeight = 780;
            ToolsExpanded = false;
            ActiveToolsTabIndex = 0;
            ReplyTemplates = new List<AutoReplyTemplateConfig>();
            QuickCommands = new List<QuickCommandConfig>();
            ProtocolEnabled = false;
            ProtocolDisplayMode = 0;
            ProtocolRules = new List<ProtocolRuleConfig>();
            AiProviderPreset = "DeepSeek";
            AiBaseUrl = "https://api.deepseek.com/v1";
            AiModel = "deepseek-chat";
            AiApiKeyProtected = string.Empty;
        }

        public static AppConfig CreateDefault()
        {
            var config = new AppConfig();
            config.ReplyTemplates.Add(new AutoReplyTemplateConfig
            {
                Name = "模板 1",
                Enabled = true,
                TriggerText = "11 22",
                Frames = new List<AutoReplyFrameConfig>
                {
                    new AutoReplyFrameConfig
                    {
                        DelayMilliseconds = 100,
                        HexData = "22 33"
                    }
                }
            });
            config.QuickCommands.Add(new QuickCommandConfig
            {
                Name = "AT测试",
                Enabled = true,
                IsHex = false,
                Payload = "AT"
            });
            config.QuickCommands.Add(new QuickCommandConfig
            {
                Name = "查询帧",
                Enabled = false,
                IsHex = true,
                Payload = "AA 55 01 0D"
            });
            config.ProtocolRules.Add(ProtocolRuleConfig.CreateSampleRule());
            return config;
        }

        public void EnsureDefaults()
        {
            if (string.IsNullOrWhiteSpace(BaudRate))
                BaudRate = "115200";
            if (string.IsNullOrWhiteSpace(DataBits))
                DataBits = "8";
            if (string.IsNullOrWhiteSpace(StopBits))
                StopBits = "1";
            if (string.IsNullOrWhiteSpace(EncodingName))
                EncodingName = "UTF-8";
            if (TimerIntervalMs < 10 || TimerIntervalMs > 3600000)
                TimerIntervalMs = 1000;
            if (ChecksumModeIndex < 0 || ChecksumModeIndex > 7)
                ChecksumModeIndex = 0;
            if (PlotMaxPoints < 50 || PlotMaxPoints > 5000)
                PlotMaxPoints = 500;
            if (BatchIntervalMs < 10 || BatchIntervalMs > 60000)
                BatchIntervalMs = 200;
            if (SendHistory == null)
                SendHistory = new List<string>();
            if (ReplyTemplates == null || ReplyTemplates.Count == 0)
            {
                ReplyTemplates = new List<AutoReplyTemplateConfig>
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
            if (QuickCommands == null)
                QuickCommands = new List<QuickCommandConfig>();
            if (ProtocolDisplayMode < 0 || ProtocolDisplayMode > 2)
                ProtocolDisplayMode = 0;
            if (ProtocolRules == null || ProtocolRules.Count == 0)
            {
                ProtocolRules = new List<ProtocolRuleConfig>
                {
                    ProtocolRuleConfig.CreateSampleRule()
                };
            }
            if (string.IsNullOrWhiteSpace(AiProviderPreset))
                AiProviderPreset = "DeepSeek";
            if (AiBaseUrl == null)
                AiBaseUrl = "https://api.deepseek.com/v1";
            if (AiModel == null)
                AiModel = "deepseek-chat";
            if (AiApiKeyProtected == null)
                AiApiKeyProtected = string.Empty;
        }
    }
}
