# PdfMergeKit

Printmaker's Toolkit — 基于 .NET 10 + WPF 的 Windows 桌面 PDF 处理工具，专为印刷/出版工作流设计。

## 功能

### 图片转 PDF
将包含图片的文件夹批量转换为独立 PDF 文件，每个文件夹生成一个 PDF：
- 拖拽文件夹到界面或通过面板添加
- 支持 JPG、PNG、BMP、GIF、TIFF、WebP、SVG、HEIC/HEIF 格式
- 支持 A4 / Letter / Legal / 原始尺寸 四种页面设置
- 自动按自然排序排列图片（如 page2.jpg 排在 page10.jpg 之前）

### PDF 合并
将多个 PDF 文件合并为单个 PDF：
- 拖拽 PDF 文件或通过面板批量选择
- 保留原始页面质量与顺序
- 输出文件自动带时间戳命名

### 通用特性
- 拖拽放入（Drag & Drop）快速添加任务
- 实时进度条与状态反馈
- 任务可取消（ABORT）
- 深色主题 + 浅色主题切换
- 自定义窗口边框（无系统标题栏）
- Inno Setup 安装包

## 截图

> 应用采用印刷工坊风格设计：自定义窗口镶边、配准标记（registration marks）、CMYK 校准条、网点图案（halftone dot）叠加。

## 技术栈

| 组件 | 用途 |
|------|------|
| .NET 10 + WPF | UI 框架 |
| [PdfSharpCore](https://github.com/ststeiger/PdfSharpCore) | PDF 生成与合并 |
| [Magick.NET](https://github.com/dlemstra/Magick.NET) | 图片解码（HEIC/WebP/SVG 等复杂格式） |
| [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) | 图片尺寸获取 |
| [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) | MVVM 架构（数据绑定、命令、通知） |
| [Inno Setup](https://jrsoftware.org/isinfo.php) | Windows 安装包生成 |

## 项目结构

```
PdfMergeKit/
├── PdfMergeKit.Core/           # 核心业务逻辑（平台无关）
│   ├── Services/               # ImageToPdfService, PdfMergeService
│   ├── Models/                 # 任务模型、处理结果、页面尺寸
│   └── Helpers/                # 图片加载、自然排序
├── PdfMergeKit.Core.Tests/     # 单元测试
├── PdfMergeKit.UI/             # WPF 桌面应用
│   ├── Views/                  # MainWindow
│   ├── ViewModels/             # MainViewModel (MVVM)
│   ├── Themes/                 # DarkTheme, LightTheme
│   ├── Helpers/                # FolderPicker
│   └── Assets/                 # 图标资源
└── installer.iss               # Inno Setup 安装脚本
```

## 构建

```bash
# 还原依赖并编译
dotnet build

# 运行单元测试
dotnet test

# 发布为单文件应用（自包含）
dotnet publish PdfMergeKit.UI -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

## 生成安装包

1. 安装 [Inno Setup](https://jrsoftware.org/isdl.php)
2. 先执行 `dotnet publish` 生成 `publish/` 输出
3. 编译安装脚本：

```bash
ISCC.exe installer.iss
```

安装包将生成在 `installer/` 目录下。

## 许可

MIT License
