# SComAssistant 串口调试助手

基于 **.NET Framework 4.8 WinForms**（C# 7.3）开发的轻量级、**零外部 NuGet 依赖**、现代 Fluent 风格串口调试与协议分析工具，完整支持 Visual Studio WinForms 设计器可视化编辑。

---

## 核心特性

### 1. 串口连接与流控
- **友好设备名与热插拔**：通过 WMI（`Win32_PnPEntity`）自动解析串口友好名称，监听 `WM_DEVICECHANGE` 防抖自动刷新与异常断线检测。
- **完整串口参数**：波特率（支持自定义）、数据位、停止位、校验位、RTS/CTS 硬件流控、实时 DTR/RTS 控制线切换。
- **配置持久化**：所有窗口布局、串口参数、发送历史、快捷指令、自动应答模板、协议规则及 AI 接口配置均自动以原子 JSON 方式保存到 `%AppData%\SComAssistant\config.json`。

### 2. 收发控制台
- **双模式收发**：支持 HEX / 文本收发、UTF-8 / GBK / ASCII 跨包无损流式解码、自动换行、暂停显示（后台继续接收缓存）。
- **清晰日志回显**：支持时间戳与 `[RX]` / `[TX]` / `[AUTO:模板名]` 彩色标签回显，支持导出 `.txt` / `.log` 文本日志或原始 `.bin` 二进制接收缓存。
- **发送增强**：支持 `Ctrl+Enter` 快捷发送、行尾换行符选择、发送历史记录、定时循环发送，以及发送前**自动追加校验码**（7 种常用算法）。

### 3. 右侧扩展工具栏
- **快捷指令**：增删改、上移/下移、HEX/文本切换、单条发送与按间隔批量顺序发送勾选指令。
- **自动应答**：支持 **HEX（含 `??` / `**` 通配符）** 与 **ASCII 文本** 触发、多帧延迟序列、实时命中计数、JSON 模板导入导出。
- **校验计算器**：实时计算 `CRC16-Modbus(低前/高前)`、`CRC16-CCITT`、`XOR8`、`SUM8`、`LRC`、`CRC32`，支持从发送区同步及一键回填带校验完整帧。
- **实时波形绘图**：自动解析 CSV 或 `key:value` / `key=value` 多通道数值流，自动纵轴缩放、暂停/清空、导出 CSV。

### 4. 自定义二进制协议自动翻译（`协议解析`）
- **流式拆帧**：支持 **固定帧长**、**长度字节动态帧长**（偏移 + 附加字节）、**帧尾分隔** 和 **帧间隔超时（35ms）**，自动处理拆包、粘包与前导杂字节跳过。
- **字段解析**：支持 `uint8` / `int8` / `uint16` / `int16` / `uint32` / `int32` / `float32` / `hex` / `ascii` / `bit`（位域及逐位标志展开）、大小端（`BE`/`LE`）、缩放系数、偏置、单位与枚举映射。
- **校验验证**：自动验证 7 种校验算法（支持自定义校验起始偏移），输出 `CRC✓` / `CRC✗(期望 XX XX)`。
- **双显示模式**：可切换 **接收区+面板** / **仅接收区** / **仅面板**；右侧「实时译文」支持逐帧查看完整 HEX 拆解与导出 CSV。
- **协议表导入导出**：支持直接编辑表格，以及 **Excel（`.xlsx`）**、**CSV**（自动识别 UTF-8 / GBK）和 **JSON** 导入导出（内置模板下载）。

### 5. AI 智能导入协议表
- **直连 AI 接口（OpenAI 兼容）**：内置 `DeepSeek`、`通义千问 (Qwen)`、`智谱 GLM`、`Kimi`、`OpenAI`、`Gemini (OpenAI兼容)`、`本地 Ollama (离线)`、`自定义接口` 预设；**API Key 使用 Windows DPAPI 本地加密保存**。
- **手动网页 AI（免 API 费用）**：一键复制优化提示词（支持输出可下载 `protocol_rules.json` 文件或紧凑 ```` ```json ```` 代码块），支持 **「导入 AI 文件」** 或 **「从剪贴板解析」**。
- **多源文档输入**：支持导入多工作表 `.xlsx`、`.docx`（含表格）、`.csv` / `.txt` / `.md` / `.json`、直接粘贴文本，以及上传或剪贴板粘贴协议截图（多模态识图）。
- **安全预览**：AI 返回结果先在右侧表格与「原始 JSON」标签页预览确认，支持 **追加** 或 **替换** 写入当前协议表。

---

## 环境与编译

- **运行环境**：Windows 10 / 11，.NET Framework 4.8
- **开发工具**：Visual Studio 2022+（或 .NET SDK / MSBuild）

### 使用 Visual Studio 打开
双击打开 `SComAssistant\SComAssistant.slnx`，直接生成并运行即可。

### 命令行编译
```powershell
dotnet msbuild "SComAssistant\SComAssistant\SComAssistant.csproj" /t:Build /p:Configuration=Release
```

输出可执行文件位于：`SComAssistant\SComAssistant\bin\Release\SComAssistant.exe`

---

## 目录结构

```text
My-SComAssistant/
└── SComAssistant/
    ├── SComAssistant.slnx
    └── SComAssistant/
        ├── Assets/
        │   └── app.ico                 # 多分辨率 Fluent 应用图标 (16~256px)
        ├── Controls/
        │   ├── CardPanel.cs            # 圆角卡片容器控件
        │   ├── RoundedButton.cs        # 无阴影自绘圆角按钮控件
        │   └── WaveformPlotControl.cs  # 多通道实时波形绘图控件
        ├── Models/
        │   ├── AppConfig.cs            # 应用配置数据模型
        │   └── ProtocolModels.cs       # 协议规则与字段定义模型
        ├── Services/
        │   ├── AiProtocolAssistant.cs  # AI 接口调用、提示词、容错 JSON 解析与 DPAPI 加密
        │   ├── AppConfigStore.cs       # JSON 配置原子读写与模板导入导出
        │   ├── AutoReplyEngine.cs      # 自动应答匹配与延迟发送引擎
        │   ├── ProtocolDocumentReader.cs # .xlsx / .docx / 文本 / 截图读取器
        │   ├── ProtocolParser.cs       # 流式自定义二进制协议解析引擎
        │   ├── ProtocolTableCodec.cs   # 协议表 .xlsx / .csv / .json 编解码
        │   ├── SerialPortCatalog.cs    # WMI 串口枚举与友好名称
        │   └── SerialSession.cs        # 线程安全串口收发会话封装
        ├── Utils/
        │   ├── ChecksumCalculator.cs   # 7 种常用校验算法实现
        │   ├── HexCodec.cs             # HEX 与通配符掩码编解码
        │   └── WaveformParser.cs       # 波形文本流解析器
        ├── AiProtocolImportForm.cs     # AI 智能导入协议表对话框
        ├── AiProtocolImportForm.Designer.cs
        ├── Form1.cs                    # 主窗口业务逻辑
        ├── Form1.Designer.cs           # 主窗口纯 CodeDom 设计器布局
        └── SComAssistant.csproj
```
