# PdfMergeKit 设计规格

## 概述

基于 .NET 10 + WinUI 3 的桌面PDF处理工具，提供图片合并为PDF、多PDF合并功能。

## 技术栈

| 组件 | 技术 | 许可证 |
|------|------|--------|
| 运行时 | .NET 10 | MIT |
| UI框架 | WinUI 3 | MIT |
| PDF处理 | PdfSharpCore | MIT |
| 常见图片 | SixLabors.ImageSharp | Apache 2.0 |
| 特殊格式 | Magick.NET (HEIC/SVG等) | Apache 2.0 |

## 功能需求

### 图片→PDF（支持批量）

- 选择一个或多个文件夹（每个文件夹→一个PDF）
- 支持格式：JPEG, PNG, BMP, TIFF, WebP, GIF, SVG, HEIC 等
- 图片按文件名自然排序（Windows Explorer 顺序）
- 页面尺寸可选：原图自适应 / A4 / Letter / Legal
- 无页数限制

### PDF合并（单任务）

- 选择多个PDF文件，合并为一个PDF
- 合并顺序按用户排列顺序
- 保留原始PDF内容质量

### 通用

- 输出路径：默认路径 + 用户可自定义
- 交互：拖拽 + 文件选择对话框
- 进度条显示处理进度
- 处理完成后通知结果

## 项目结构

```
PdfMergeKit/
├── PdfMergeKit.Core/              # 核心处理库
│   ├── Services/
│   │   ├── IImageToPdfService.cs
│   │   ├── ImageToPdfService.cs
│   │   ├── IPdfMergeService.cs
│   │   └── PdfMergeService.cs
│   ├── Models/
│   │   ├── ImageMergeTask.cs
│   │   ├── PdfMergeTask.cs
│   │   ├── PageSizeOption.cs
│   │   └── ProcessingResult.cs
│   └── PdfMergeKit.Core.csproj
├── PdfMergeKit.UI/                # WinUI 3 界面
│   ├── ViewModels/
│   │   └── MainViewModel.cs
│   ├── Views/
│   │   └── MainWindow.xaml
│   ├── Helpers/
│   │   └── DragDropHelper.cs
│   └── PdfMergeKit.UI.csproj
└── PdfMergeKit.sln
```

## 核心模型

### PageSizeOption（枚举）

- `Original` — 使用图片原始像素尺寸
- `A4` — 210×297mm
- `Letter` — 215.9×279.4mm
- `Legal` — 215.9×355.6mm

### ImageMergeTask

| 字段 | 类型 | 说明 |
|------|------|------|
| FolderPath | string | 图片所在文件夹路径 |
| OutputPath | string | 输出PDF路径 |
| PageSize | PageSizeOption | 页面尺寸选项 |

### PdfMergeTask

| 字段 | 类型 | 说明 |
|------|------|------|
| InputPdfPaths | List\<string\> | 按顺序排列的源PDF路径 |
| OutputPath | string | 输出PDF路径 |

### ProcessingResult

| 字段 | 类型 | 说明 |
|------|------|------|
| Success | bool | 是否成功 |
| OutputPath | string | 输出文件路径 |
| ErrorMessage | string | 错误信息 |
| PageCount | int | 生成的PDF页数 |

## 服务接口

```csharp
interface IImageToPdfService
{
    ProcessingResult Convert(ImageMergeTask task, IProgress<int>? progress = null);
    List<ProcessingResult> ConvertBatch(IEnumerable<ImageMergeTask> tasks, IProgress<int>? progress = null);
}

interface IPdfMergeService
{
    ProcessingResult Merge(PdfMergeTask task);
}
```

## UI设计

### 布局

单窗口应用，左侧功能区 + 右侧拖拽操作区 + 底部状态栏。

### 模式切换

- **图片→PDF 模式**（默认）：拖拽区接受文件夹，任务列表显示文件夹路径
- **PDF合并模式**：拖拽区接受PDF文件，任务列表支持拖拽排序

### 交互

- 从文件管理器拖入文件/文件夹
- 点击按钮打开文件/文件夹选择对话框
- 输出目录默认记忆上次选择
- 底部进度条 + 状态栏文字
- 完成后弹出结果通知

## 错误处理

- 不支持的图片格式：跳过并警告，不中断批量处理
- 文件夹无图片：返回错误结果
- PDF损坏：跳过该文件并提示
- 输出路径无权限：提前校验，返回明确错误
- 所有异常在Core层捕获，转换为 ProcessingResult.ErrorMessage

## 非功能需求

- 无页数限制，可处理大PDF
- 大文件操作使用流式处理，避免全部加载到内存
- 批量操作可中途取消（CancellationToken）
- Core层无UI依赖，可独立单元测试
