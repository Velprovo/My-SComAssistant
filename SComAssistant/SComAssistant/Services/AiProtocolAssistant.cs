using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using SComAssistant.Models;

namespace SComAssistant.Services
{
    public sealed class AiProviderPreset
    {
        public string Name { get; set; }
        public string BaseUrl { get; set; }
        public string DefaultModel { get; set; }
        public bool RequiresApiKey { get; set; }
        public bool SupportsVisionHint { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public static class SecretProtector
    {
        private const string Prefix = "dpapi:";

        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            try
            {
                var bytes = Encoding.UTF8.GetBytes(plainText);
                var encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
                return Prefix + Convert.ToBase64String(encrypted);
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string Unprotect(string stored)
        {
            if (string.IsNullOrEmpty(stored))
                return string.Empty;

            if (!stored.StartsWith(Prefix, StringComparison.Ordinal))
                return stored;

            try
            {
                var encrypted = Convert.FromBase64String(stored.Substring(Prefix.Length));
                var plainBytes = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    public static class AiProtocolAssistant
    {
        private static readonly HttpClient SharedHttpClient = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }
            catch
            {
            }

            var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(120);
            return client;
        }

        public static readonly AiProviderPreset[] Presets =
        {
            new AiProviderPreset { Name = "DeepSeek", BaseUrl = "https://api.deepseek.com/v1", DefaultModel = "deepseek-chat", RequiresApiKey = true, SupportsVisionHint = false },
            new AiProviderPreset { Name = "通义千问 (Qwen)", BaseUrl = "https://dashscope.aliyuncs.com/compatible-mode/v1", DefaultModel = "qwen-vl-max", RequiresApiKey = true, SupportsVisionHint = true },
            new AiProviderPreset { Name = "智谱 GLM", BaseUrl = "https://open.bigmodel.cn/api/paas/v4", DefaultModel = "glm-4v-flash", RequiresApiKey = true, SupportsVisionHint = true },
            new AiProviderPreset { Name = "Kimi (Moonshot)", BaseUrl = "https://api.moonshot.cn/v1", DefaultModel = "moonshot-v1-8k", RequiresApiKey = true, SupportsVisionHint = false },
            new AiProviderPreset { Name = "OpenAI", BaseUrl = "https://api.openai.com/v1", DefaultModel = "gpt-4o-mini", RequiresApiKey = true, SupportsVisionHint = true },
            new AiProviderPreset { Name = "Gemini (OpenAI兼容)", BaseUrl = "https://generativelanguage.googleapis.com/v1beta/openai", DefaultModel = "gemini-2.5-flash", RequiresApiKey = true, SupportsVisionHint = true },
            new AiProviderPreset { Name = "本地 Ollama (离线)", BaseUrl = "http://localhost:11434/v1", DefaultModel = "qwen2.5:7b", RequiresApiKey = false, SupportsVisionHint = false },
            new AiProviderPreset { Name = "自定义接口", BaseUrl = "", DefaultModel = "", RequiresApiKey = false, SupportsVisionHint = true }
        };

        public static AiProviderPreset FindPreset(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                for (var i = 0; i < Presets.Length; i++)
                {
                    if (string.Equals(Presets[i].Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                        return Presets[i];
                }
            }
            return Presets[0];
        }

        private static string BuildProtocolSchemaSpec()
        {
            return "每个规则对象的字段定义如下：\r\n" +
                   "- Name (string): 协议帧名称（中文简短）\r\n" +
                   "- Enabled (bool): 固定 true\r\n" +
                   "- Direction (string): \"ALL\"（收发通用）、\"RX\"（仅接收）或 \"TX\"（仅发送）\r\n" +
                   "- MatchPattern (string): 帧特征 HEX（空格分隔，可变字节如地址/长度用 ?? 表示，例如 \"AA 55 ?? 03\"）\r\n" +
                   "- FixedLength (int): 固定总字节数（变长帧填 0）\r\n" +
                   "- LengthByteOffset (int): 长度字段字节偏移（从 0 开始，无长度字节填 -1）\r\n" +
                   "- LengthExtraBytes (int): 总帧长 = 长度字节值 + LengthExtraBytes（无填 0）\r\n" +
                   "- TailHex (string): 帧尾 HEX（如 \"0D 0A\"，无填 \"\"）\r\n" +
                   "- ChecksumModeIndex (int): 0=无, 1=CRC16-Modbus(低前), 2=CRC16-Modbus(高前), 3=CRC16-CCITT, 4=XOR8, 5=SUM8, 6=LRC, 7=CRC32\r\n" +
                   "- ChecksumStartOffset (int): 校验计算起始字节偏移（通常为 0 或 2）\r\n" +
                   "- Fields (array): 字段定义列表，每项包含：\r\n" +
                   "  - Name (string): 字段名\r\n" +
                   "  - ByteOffset (int): 字节偏移（从 0 开始）\r\n" +
                   "  - ByteLength (int): 字节长度（数值类型按类型字节数填 1/2/4，变长 hex/ascii 可填 0）\r\n" +
                   "  - DataType (string): 仅限 uint8, int8, uint16, int16, uint32, int32, float32, hex, ascii, bit\r\n" +
                   "  - Endian (string): \"BE\"（大端/高字节在前）或 \"LE\"（小端/低字节在前）\r\n" +
                   "  - BitRange (string): 位域如 \"0\" 或 \"2-4\"，整字节或逐位枚举留 \"\"\r\n" +
                   "  - Scale (number): 缩放系数（默认 1）\r\n" +
                   "  - Offset (number): 数值偏置（默认 0）\r\n" +
                   "  - Unit (string): 单位（如 \"℃\", \"V\", \"rpm\"，无填 \"\"）\r\n" +
                   "  - EnumMap (string): 枚举映射（分号分隔，如 \"0=待机;1=运行;2=故障\"，bit 类型可填位索引如 \"0=过压;1=过温\"）\r\n" +
                   "\r\n" +
                   "JSON 格式示例（每个字段对象保持单行紧凑写法）：\r\n" +
                   "[\r\n" +
                   "  {\r\n" +
                   "    \"Name\": \"状态上报\", \"Enabled\": true, \"Direction\": \"RX\", \"MatchPattern\": \"AA 55 ?? 03\", \"FixedLength\": 9, \"LengthByteOffset\": -1, \"LengthExtraBytes\": 0, \"TailHex\": \"\", \"ChecksumModeIndex\": 1, \"ChecksumStartOffset\": 0,\r\n" +
                   "    \"Fields\": [\r\n" +
                   "      { \"Name\": \"温度\", \"ByteOffset\": 4, \"ByteLength\": 2, \"DataType\": \"int16\", \"Endian\": \"BE\", \"BitRange\": \"\", \"Scale\": 0.1, \"Offset\": 0, \"Unit\": \"℃\", \"EnumMap\": \"\" }\r\n" +
                   "    ]\r\n" +
                   "  }\r\n" +
                   "]";
        }

        public static string BuildSystemPrompt()
        {
            return "你是嵌入式串口二进制协议分析专家。请根据用户提供的协议文档、表格或截图，提取所有可识别的协议帧规则。\r\n" +
                   "严格仅输出一个合法的纯 JSON 数组，不要包含任何解释文字或 Markdown 围栏。\r\n" +
                   "\r\n" +
                   BuildProtocolSchemaSpec();
        }

        public static string BuildWebAiSystemPrompt()
        {
            return "你是嵌入式串口二进制协议分析专家。请根据用户提供的协议文档、表格或截图，提取所有可识别的协议帧规则。\r\n" +
                   "\r\n" +
                   "【输出方式要求】\r\n" +
                   "1. 若当前平台支持生成可下载文件（如 ChatGPT / 豆包 / Claude 等），请直接生成 UTF-8 编码的 protocol_rules.json 文件供下载；\r\n" +
                   "2. 若当前平台不支持生成下载文件（如 DeepSeek 网页版等），请务必使用单个完整的 Markdown ```json 代码块输出（便于使用代码块右上角「一键复制」按钮），不要裸文本输出，也不要输出多余解释；\r\n" +
                   "3. 为防止协议条数较多时内容过长，请将 Fields 中的每个字段对象写成单行紧凑 JSON（如示例所示），不要把单个字段拆成多行；\r\n" +
                   "4. 严禁省略任何协议帧或字段，不要使用 \"...\" 或 \"// 其他省略\" 代替，确保 JSON 合法且无尾随逗号。\r\n" +
                   "\r\n" +
                   BuildProtocolSchemaSpec();
        }

        public static string BuildCopyablePrompt(string documentText, string extraHint)
        {
            var sb = new StringBuilder();
            sb.AppendLine(BuildWebAiSystemPrompt());
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(extraHint))
            {
                sb.AppendLine("补充说明：");
                sb.AppendLine(extraHint.Trim());
                sb.AppendLine();
            }

            sb.AppendLine("以下是协议内容（如有截图请一并发送给 AI）：");
            sb.AppendLine("---");
            sb.AppendLine(string.IsNullOrWhiteSpace(documentText) ? "(请在此粘贴或附上协议表/截图)" : documentText.Trim());
            sb.AppendLine("---");
            return sb.ToString();
        }

        public static string BuildApiEndpointUrl(string baseUrl)
        {
            var trimmed = (baseUrl ?? string.Empty).Trim().TrimEnd('/');
            if (string.IsNullOrEmpty(trimmed))
                throw new ArgumentException("API 地址不能为空。", "baseUrl");

            if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
                return trimmed;

            if (trimmed.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)
                || trimmed.EndsWith("/v4", StringComparison.OrdinalIgnoreCase)
                || trimmed.EndsWith("/openai", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed + "/chat/completions";
            }

            return trimmed + "/v1/chat/completions";
        }

        public static string BuildChatCompletionRequestJson(
            string model,
            string systemPrompt,
            string userText,
            IList<AttachedImageItem> images)
        {
            var sb = new StringBuilder(1024);
            sb.Append("{\"model\":").Append(JsonQuote(model));
            sb.Append(",\"temperature\":0.1");
            sb.Append(",\"messages\":[");
            sb.Append("{\"role\":\"system\",\"content\":").Append(JsonQuote(systemPrompt)).Append('}');
            sb.Append(",{\"role\":\"user\",\"content\":");

            var hasImages = images != null && images.Count > 0;
            if (!hasImages)
            {
                sb.Append(JsonQuote(userText ?? string.Empty));
            }
            else
            {
                sb.Append("[{\"type\":\"text\",\"text\":").Append(JsonQuote(userText ?? string.Empty)).Append('}');
                for (var i = 0; i < images.Count; i++)
                {
                    var img = images[i];
                    if (img == null || string.IsNullOrEmpty(img.DataUri))
                        continue;

                    sb.Append(",{\"type\":\"image_url\",\"image_url\":{\"url\":")
                      .Append(JsonQuote(img.DataUri))
                      .Append("}}");
                }
                sb.Append(']');
            }

            sb.Append("}]}");
            return sb.ToString();
        }

        public static async Task<string> AnalyzeWithApiAsync(
            string baseUrl,
            string apiKey,
            string model,
            string documentText,
            string extraHint,
            IList<AttachedImageItem> images,
            CancellationToken cancellationToken)
        {
            var endpoint = BuildApiEndpointUrl(baseUrl);
            var modelName = (model ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(modelName))
                throw new ArgumentException("模型名称不能为空。", "model");

            var userText = BuildUserMessage(documentText, extraHint, images != null ? images.Count : 0);
            var requestJson = BuildChatCompletionRequestJson(modelName, BuildSystemPrompt(), userText, images);

            using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
            {
                request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
                if (!string.IsNullOrWhiteSpace(apiKey))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());

                using (var response = await SharedHttpClient.SendAsync(request, cancellationToken).ConfigureAwait(false))
                {
                    var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!response.IsSuccessStatusCode)
                    {
                        var detail = TryExtractErrorMessage(body);
                        throw new InvalidOperationException(
                            "接口返回错误 (" + (int)response.StatusCode + " " + response.ReasonPhrase + ")：" +
                            (string.IsNullOrWhiteSpace(detail) ? Truncate(body, 300) : detail));
                    }

                    var content = ExtractAssistantContent(body);
                    if (string.IsNullOrWhiteSpace(content))
                        throw new InvalidOperationException("接口响应中未找到有效内容。");

                    return content;
                }
            }
        }

        private static string BuildUserMessage(string documentText, string extraHint, int imageCount)
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(extraHint))
            {
                sb.AppendLine("补充说明：");
                sb.AppendLine(extraHint.Trim());
                sb.AppendLine();
            }

            if (imageCount > 0)
                sb.AppendLine("已附带 " + imageCount + " 张协议截图，请结合图片识别所有协议帧与字段。");

            if (!string.IsNullOrWhiteSpace(documentText))
            {
                sb.AppendLine("以下是提取的协议文档内容：");
                sb.AppendLine(documentText.Trim());
            }
            else if (imageCount == 0)
            {
                sb.AppendLine("(空)");
            }

            sb.AppendLine();
            sb.Append("请严格仅返回 JSON 数组。");
            return sb.ToString();
        }

        private static string TryExtractErrorMessage(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return string.Empty;

            try
            {
                var doc = LoadJsonAsXml(body);
                if (doc.Root == null)
                    return string.Empty;
                var errorEl = doc.Root.Element("error");
                if (errorEl != null)
                {
                    var msgEl = errorEl.Element("message");
                    if (msgEl != null && !string.IsNullOrWhiteSpace(msgEl.Value))
                        return msgEl.Value;
                }
                var topMsg = doc.Root.Element("message");
                if (topMsg != null)
                    return topMsg.Value;
            }
            catch
            {
            }
            return string.Empty;
        }

        private static string ExtractAssistantContent(string responseBody)
        {
            var doc = LoadJsonAsXml(responseBody);
            if (doc.Root == null)
                return string.Empty;

            var choicesEl = doc.Root.Element("choices");
            if (choicesEl == null)
                return string.Empty;

            var firstChoice = choicesEl.Element("item");
            if (firstChoice == null)
                return string.Empty;

            var messageEl = firstChoice.Element("message");
            if (messageEl == null)
                return string.Empty;

            var contentEl = messageEl.Element("content");
            if (contentEl == null)
                return string.Empty;

            var typeAttr = contentEl.Attribute("type");
            if (typeAttr != null && typeAttr.Value == "array")
            {
                var sb = new StringBuilder();
                foreach (var part in contentEl.Elements("item"))
                {
                    var textEl = part.Element("text");
                    if (textEl != null)
                        sb.Append(textEl.Value);
                }
                return sb.ToString();
            }

            return contentEl.Value ?? string.Empty;
        }

        public static List<ProtocolRuleConfig> ParseRulesFromAiResponse(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
                throw new FormatException("AI 返回内容为空。");

            var cleaned = Regex.Replace(rawText, @"<think>[\s\S]*?</think>", string.Empty, RegexOptions.IgnoreCase).Trim();

            var fenceMatch = Regex.Match(cleaned, @"```(?:json)?\s*([\s\S]*?)\s*```", RegexOptions.IgnoreCase);
            if (fenceMatch.Success)
                cleaned = fenceMatch.Groups[1].Value.Trim();

            var jsonSlice = ExtractJsonPayload(cleaned);
            if (string.IsNullOrWhiteSpace(jsonSlice))
                throw new FormatException("未能从内容中找到 JSON 数组或对象。");

            XDocument doc;
            try
            {
                doc = LoadJsonAsXml(jsonSlice);
            }
            catch (Exception ex)
            {
                throw new FormatException("JSON 解析失败：" + ex.Message, ex);
            }

            if (doc.Root == null)
                throw new FormatException("JSON 内容为空。");

            var ruleElements = new List<XElement>();
            var rootType = doc.Root.Attribute("type");
            if (rootType != null && rootType.Value == "array")
            {
                foreach (var item in doc.Root.Elements("item"))
                    ruleElements.Add(item);
            }
            else
            {
                var container = FindChildIgnoreCase(doc.Root, "rules", "protocols", "items", "data", "frames");
                if (container != null && container.Attribute("type") != null && container.Attribute("type").Value == "array")
                {
                    foreach (var item in container.Elements("item"))
                        ruleElements.Add(item);
                }
                else
                {
                    ruleElements.Add(doc.Root);
                }
            }

            var rules = new List<ProtocolRuleConfig>();
            for (var i = 0; i < ruleElements.Count; i++)
            {
                var parsed = ParseSingleRule(ruleElements[i], i + 1);
                if (parsed != null)
                    rules.Add(parsed);
            }

            if (rules.Count == 0)
                throw new FormatException("未解析到任何有效协议规则。");

            return rules;
        }

        private static ProtocolRuleConfig ParseSingleRule(XElement el, int fallbackIndex)
        {
            if (el == null)
                return null;

            var name = GetString(el, "Name", "name", "rule_name", "ruleName", "协议名");
            var pattern = GetString(el, "MatchPattern", "match_pattern", "matchPattern", "pattern", "header", "帧特征HEX");
            var fieldsEl = FindChildIgnoreCase(el, "Fields", "fields", "items", "字段");

            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(pattern) && fieldsEl == null)
                return null;

            var checksumRaw = GetString(el, "ChecksumModeIndex", "checksum_mode_index", "checksumModeIndex", "checksum_mode", "checksumMode", "checksum", "crc", "校验算法");
            var checksumIndex = ParseChecksumFlexible(checksumRaw);

            var rule = new ProtocolRuleConfig
            {
                Name = string.IsNullOrWhiteSpace(name) ? ("协议 " + fallbackIndex) : name.Trim(),
                Enabled = GetBool(el, true, "Enabled", "enabled", "启用"),
                Direction = ProtocolRuleConfig.NormalizeDirection(GetString(el, "Direction", "direction", "dir", "方向")),
                MatchPattern = (pattern ?? string.Empty).Trim(),
                FixedLength = Math.Max(0, GetInt(el, 0, "FixedLength", "fixed_length", "fixedLength", "frame_length", "length", "固定帧长")),
                LengthByteOffset = GetInt(el, -1, "LengthByteOffset", "length_byte_offset", "lengthByteOffset", "length_offset", "长度字节偏移"),
                LengthExtraBytes = Math.Max(0, GetInt(el, 0, "LengthExtraBytes", "length_extra_bytes", "lengthExtraBytes", "长度附加字节")),
                TailHex = (GetString(el, "TailHex", "tail_hex", "tailHex", "tail", "帧尾HEX") ?? string.Empty).Trim(),
                ChecksumModeIndex = checksumIndex,
                ChecksumStartOffset = Math.Max(0, GetInt(el, 0, "ChecksumStartOffset", "checksum_start_offset", "checksumStartOffset", "crc_start", "校验起始偏移")),
                Fields = new List<ProtocolFieldConfig>()
            };

            if (fieldsEl != null)
            {
                foreach (var fEl in fieldsEl.Elements("item"))
                {
                    var field = ParseSingleField(fEl, rule.Fields.Count + 1);
                    if (field != null)
                        rule.Fields.Add(field);
                }
            }

            return rule;
        }

        private static ProtocolFieldConfig ParseSingleField(XElement el, int fallbackIndex)
        {
            if (el == null)
                return null;

            var name = GetString(el, "Name", "name", "field_name", "fieldName", "字段名");
            var rawType = GetString(el, "DataType", "data_type", "dataType", "type", "数据类型");
            var rawEndian = GetString(el, "Endian", "endian", "byte_order", "byteOrder", "字节序");

            return new ProtocolFieldConfig
            {
                Name = string.IsNullOrWhiteSpace(name) ? ("字段" + fallbackIndex) : name.Trim(),
                ByteOffset = Math.Max(0, GetInt(el, 0, "ByteOffset", "byte_offset", "byteOffset", "offset_byte", "字节偏移")),
                ByteLength = GetInt(el, 1, "ByteLength", "byte_length", "byteLength", "length", "len", "字节长度"),
                DataType = NormalizeDataType(rawType),
                Endian = string.Equals((rawEndian ?? string.Empty).Trim(), "LE", StringComparison.OrdinalIgnoreCase)
                    || (rawEndian ?? string.Empty).Contains("小端")
                    || string.Equals((rawEndian ?? string.Empty).Trim(), "little", StringComparison.OrdinalIgnoreCase)
                    ? "LE"
                    : "BE",
                BitRange = (GetString(el, "BitRange", "bit_range", "bitRange", "bits", "位范围") ?? string.Empty).Trim(),
                Scale = GetDouble(el, 1.0, "Scale", "scale", "factor", "系数"),
                Offset = GetDouble(el, 0.0, "Offset", "offset", "bias", "偏置"),
                Unit = (GetString(el, "Unit", "unit", "单位") ?? string.Empty).Trim(),
                EnumMap = (GetString(el, "EnumMap", "enum_map", "enumMap", "enum", "枚举映射") ?? string.Empty).Trim()
            };
        }

        private static int ParseChecksumFlexible(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            int num;
            if (int.TryParse(text.Trim(), out num) && num >= 0 && num <= 7)
                return num;

            return ProtocolTableCodec.ParseChecksumModeIndex(text);
        }

        private static string NormalizeDataType(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "uint8";
            var t = text.Trim().ToLowerInvariant();
            switch (t)
            {
                case "uint8":
                case "u8":
                case "byte":
                    return "uint8";
                case "int8":
                case "i8":
                case "sbyte":
                    return "int8";
                case "uint16":
                case "u16":
                case "ushort":
                    return "uint16";
                case "int16":
                case "i16":
                case "short":
                    return "int16";
                case "uint32":
                case "u32":
                case "uint":
                    return "uint32";
                case "int32":
                case "i32":
                case "int":
                    return "int32";
                case "float":
                case "float32":
                case "f32":
                case "single":
                    return "float32";
                case "hex":
                case "bytes":
                    return "hex";
                case "ascii":
                case "string":
                case "str":
                    return "ascii";
                case "bit":
                case "bits":
                case "bool":
                    return "bit";
                default:
                    return "uint8";
            }
        }

        public static string FormatRulesAsJson(List<ProtocolRuleConfig> rules)
        {
            var list = rules ?? new List<ProtocolRuleConfig>();
            var serializer = new DataContractJsonSerializer(typeof(List<ProtocolRuleConfig>));
            using (var ms = new MemoryStream())
            {
                using (var writer = JsonReaderWriterFactory.CreateJsonWriter(ms, Encoding.UTF8, true, true, "  "))
                {
                    serializer.WriteObject(writer, list);
                    writer.Flush();
                }
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        private static string ExtractJsonPayload(string text)
        {
            var firstArr = text.IndexOf('[');
            var lastArr = text.LastIndexOf(']');
            var firstObj = text.IndexOf('{');
            var lastObj = text.LastIndexOf('}');

            if (firstArr >= 0 && lastArr > firstArr && (firstObj < 0 || firstArr < firstObj))
                return text.Substring(firstArr, lastArr - firstArr + 1);

            if (firstObj >= 0 && lastObj > firstObj)
                return text.Substring(firstObj, lastObj - firstObj + 1);

            return string.Empty;
        }

        private static XDocument LoadJsonAsXml(string json)
        {
            var bytes = Encoding.UTF8.GetBytes(json);
            using (var reader = JsonReaderWriterFactory.CreateJsonReader(bytes, System.Xml.XmlDictionaryReaderQuotas.Max))
            {
                return XDocument.Load(reader);
            }
        }

        private static XElement FindChildIgnoreCase(XElement parent, params string[] names)
        {
            if (parent == null || names == null)
                return null;

            foreach (var child in parent.Elements())
            {
                var local = child.Name.LocalName;
                for (var i = 0; i < names.Length; i++)
                {
                    if (string.Equals(local, names[i], StringComparison.OrdinalIgnoreCase))
                        return child;
                }
            }
            return null;
        }

        private static string GetString(XElement el, params string[] names)
        {
            var child = FindChildIgnoreCase(el, names);
            if (child == null)
                return string.Empty;
            var typeAttr = child.Attribute("type");
            if (typeAttr != null && typeAttr.Value == "null")
                return string.Empty;
            return child.Value ?? string.Empty;
        }

        private static bool GetBool(XElement el, bool defaultValue, params string[] names)
        {
            var raw = GetString(el, names).Trim().ToLowerInvariant();
            if (raw.Length == 0)
                return defaultValue;
            if (raw == "true" || raw == "1" || raw == "yes" || raw == "是")
                return true;
            if (raw == "false" || raw == "0" || raw == "no" || raw == "否")
                return false;
            return defaultValue;
        }

        private static int GetInt(XElement el, int defaultValue, params string[] names)
        {
            var raw = GetString(el, names).Trim();
            if (raw.Length == 0)
                return defaultValue;
            double d;
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return (int)Math.Round(d);
            return defaultValue;
        }

        private static double GetDouble(XElement el, double defaultValue, params string[] names)
        {
            var raw = GetString(el, names).Trim();
            if (raw.Length == 0)
                return defaultValue;
            double d;
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;
            return defaultValue;
        }

        private static string JsonQuote(string value)
        {
            var sb = new StringBuilder();
            sb.Append('"');
            if (value != null)
            {
                for (var i = 0; i < value.Length; i++)
                {
                    var c = value[i];
                    switch (c)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\b': sb.Append("\\b"); break;
                        case '\f': sb.Append("\\f"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (c < ' ')
                                sb.AppendFormat("\\u{0:X4}", (int)c);
                            else
                                sb.Append(c);
                            break;
                    }
                }
            }
            sb.Append('"');
            return sb.ToString();
        }

        private static string Truncate(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLen)
                return text ?? string.Empty;
            return text.Substring(0, maxLen) + "...";
        }
    }
}
