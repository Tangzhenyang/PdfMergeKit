# PdfMergeKit Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a WinUI 3 desktop app that merges images into PDFs (batch: each folder → one PDF) and merges multiple PDFs into one.

**Architecture:** Two-project solution — `PdfMergeKit.Core` (pure C# class library, all PDF logic) and `PdfMergeKit.UI` (WinUI 3, MVVM with CommunityToolkit.Mvvm). Core is UI-free and independently testable.

**Tech Stack:** .NET 10, WinUI 3, PdfSharpCore (MIT), SixLabors.ImageSharp (Apache 2.0), Magick.NET (Apache 2.0), CommunityToolkit.Mvvm, xUnit

---

## File Map

```
PdfMergeKit/
├── PdfMergeKit.sln
├── PdfMergeKit.Core/
│   ├── PdfMergeKit.Core.csproj
│   ├── Models/
│   │   ├── PageSizeOption.cs
│   │   ├── ImageMergeTask.cs
│   │   ├── PdfMergeTask.cs
│   │   └── ProcessingResult.cs
│   ├── Helpers/
│   │   ├── NaturalSortComparer.cs
│   │   └── ImageLoader.cs
│   └── Services/
│       ├── IImageToPdfService.cs
│       ├── ImageToPdfService.cs
│       ├── IPdfMergeService.cs
│       └── PdfMergeService.cs
├── PdfMergeKit.Core.Tests/
│   ├── PdfMergeKit.Core.Tests.csproj
│   ├── NaturalSortComparerTests.cs
│   ├── ImageToPdfServiceTests.cs
│   └── PdfMergeServiceTests.cs
└── PdfMergeKit.UI/
    ├── PdfMergeKit.UI.csproj
    ├── App.xaml / App.xaml.cs
    ├── ViewModels/
    │   ├── MainViewModel.cs
    │   └── RelayCommand.cs
    ├── Views/
    │   └── MainWindow.xaml / MainWindow.xaml.cs
    └── Helpers/
        └── DragDropHelper.cs
```

---

### Task 1: Create solution and project structure

**Files:**
- Create: `PdfMergeKit.sln`
- Create: `PdfMergeKit.Core/PdfMergeKit.Core.csproj`
- Create: `PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj`
- Create: `PdfMergeKit.UI/PdfMergeKit.UI.csproj`

- [ ] **Step 1: Create solution and Core project**

```bash
cd C:\Work\WorkSpace\PdfMergeKit
dotnet new sln -n PdfMergeKit
dotnet new classlib -n PdfMergeKit.Core -f net10.0
dotnet sln add PdfMergeKit.Core/PdfMergeKit.Core.csproj
```

- [ ] **Step 2: Add NuGet packages to Core**

```bash
cd PdfMergeKit.Core
dotnet add package PdfSharpCore --version 1.3.65
dotnet add package SixLabors.ImageSharp --version 3.1.7
dotnet add package Magick.NET-Q8-AnyCPU --version 14.5.0
```

- [ ] **Step 3: Create Core.Tests project**

```bash
cd C:\Work\WorkSpace\PdfMergeKit
dotnet new xunit -n PdfMergeKit.Core.Tests -f net10.0
dotnet sln add PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj
cd PdfMergeKit.Core.Tests
dotnet add reference ../PdfMergeKit.Core/PdfMergeKit.Core.csproj
dotnet add package Microsoft.NET.Test.Sdk
dotnet add package xunit.runner.visualstudio
```

- [ ] **Step 4: Create WinUI 3 project**

> 前置条件：安装 Windows App SDK 工作负载
> `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned` (if needed for VS setup)

```bash
cd C:\Work\WorkSpace\PdfMergeKit
dotnet new winui -n PdfMergeKit.UI
dotnet sln add PdfMergeKit.UI/PdfMergeKit.UI.csproj
cd PdfMergeKit.UI
dotnet add reference ../PdfMergeKit.Core/PdfMergeKit.Core.csproj
dotnet add package CommunityToolkit.Mvvm --version 8.4.0
```

- [ ] **Step 5: Remove default Class1.cs from Core**

```bash
rm C:\Work\WorkSpace\PdfMergeKit\PdfMergeKit.Core\Class1.cs
```

- [ ] **Step 6: Create directory structure**

```bash
cd C:\Work\WorkSpace\PdfMergeKit
mkdir PdfMergeKit.Core\Models
mkdir PdfMergeKit.Core\Helpers
mkdir PdfMergeKit.Core\Services
mkdir PdfMergeKit.UI\ViewModels
mkdir PdfMergeKit.UI\Views
mkdir PdfMergeKit.UI\Helpers
```

- [ ] **Step 7: Build to verify**

```bash
cd C:\Work\WorkSpace\PdfMergeKit
dotnet build
```
Expected: Build succeeds for Core and Core.Tests. UI may need Windows App SDK workload.

---

### Task 2: Core Models

**Files:**
- Create: `PdfMergeKit.Core/Models/PageSizeOption.cs`
- Create: `PdfMergeKit.Core/Models/ImageMergeTask.cs`
- Create: `PdfMergeKit.Core/Models/PdfMergeTask.cs`
- Create: `PdfMergeKit.Core/Models/ProcessingResult.cs`

- [ ] **Step 1: Write PageSizeOption enum**

`PdfMergeKit.Core/Models/PageSizeOption.cs`:
```csharp
namespace PdfMergeKit.Core.Models;

public enum PageSizeOption
{
    Original,
    A4,
    Letter,
    Legal
}
```

- [ ] **Step 2: Write ImageMergeTask**

`PdfMergeKit.Core/Models/ImageMergeTask.cs`:
```csharp
namespace PdfMergeKit.Core.Models;

public class ImageMergeTask
{
    public string FolderPath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public PageSizeOption PageSize { get; set; } = PageSizeOption.Original;
}
```

- [ ] **Step 3: Write PdfMergeTask**

`PdfMergeKit.Core/Models/PdfMergeTask.cs`:
```csharp
namespace PdfMergeKit.Core.Models;

public class PdfMergeTask
{
    public List<string> InputPdfPaths { get; set; } = [];
    public string OutputPath { get; set; } = string.Empty;
}
```

- [ ] **Step 4: Write ProcessingResult**

`PdfMergeKit.Core/Models/ProcessingResult.cs`:
```csharp
namespace PdfMergeKit.Core.Models;

public class ProcessingResult
{
    public bool Success { get; set; }
    public string OutputPath { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public int PageCount { get; set; }
}
```

- [ ] **Step 5: Build**

```bash
dotnet build PdfMergeKit.Core/PdfMergeKit.Core.csproj
```
Expected: Build succeeds.

---

### Task 3: NaturalSortComparer

**Files:**
- Create: `PdfMergeKit.Core/Helpers/NaturalSortComparer.cs`
- Create: `PdfMergeKit.Core.Tests/NaturalSortComparerTests.cs`

- [ ] **Step 1: Write the failing test**

`PdfMergeKit.Core.Tests/NaturalSortComparerTests.cs`:
```csharp
using PdfMergeKit.Core.Helpers;

namespace PdfMergeKit.Core.Tests;

public class NaturalSortComparerTests
{
    [Fact]
    public void Sort_HandlesNumericOrdering()
    {
        var files = new[] { "img10.jpg", "img2.jpg", "img1.jpg", "img20.jpg" };
        Array.Sort(files, new NaturalSortComparer());
        Assert.Equal("img1.jpg", files[0]);
        Assert.Equal("img2.jpg", files[1]);
        Assert.Equal("img10.jpg", files[2]);
        Assert.Equal("img20.jpg", files[3]);
    }

    [Fact]
    public void Sort_HandlesMixedAlphaNumeric()
    {
        var files = new[] { "file-100.txt", "file-2.txt", "file-20.txt" };
        Array.Sort(files, new NaturalSortComparer());
        Assert.Equal("file-2.txt", files[0]);
        Assert.Equal("file-20.txt", files[1]);
        Assert.Equal("file-100.txt", files[2]);
    }

    [Fact]
    public void Sort_HandlesEqualStrings()
    {
        var comparer = new NaturalSortComparer();
        Assert.Equal(0, comparer.Compare("abc", "abc"));
    }

    [Fact]
    public void Sort_HandlesCaseInsensitive()
    {
        var files = new[] { "B.jpg", "a.jpg", "C.jpg" };
        Array.Sort(files, new NaturalSortComparer());
        Assert.Equal("a.jpg", files[0]);
        Assert.Equal("B.jpg", files[1]);
        Assert.Equal("C.jpg", files[2]);
    }
}
```

- [ ] **Step 2: Run test to verify it fails**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj --filter NaturalSortComparerTests
```
Expected: FAIL — NaturalSortComparer not found.

- [ ] **Step 3: Write NaturalSortComparer**

`PdfMergeKit.Core/Helpers/NaturalSortComparer.cs`:
```csharp
using System.Runtime.InteropServices;

namespace PdfMergeKit.Core.Helpers;

public class NaturalSortComparer : IComparer<string>
{
    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
    private static extern int StrCmpLogicalW(string x, string y);

    public int Compare(string? x, string? y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;
        return StrCmpLogicalW(x, y);
    }
}
```

- [ ] **Step 4: Run test to verify it passes**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj --filter NaturalSortComparerTests
```
Expected: 4 tests PASS.

- [ ] **Step 5: Build full solution**

```bash
dotnet build
```

---

### Task 4: ImageLoader

**Files:**
- Create: `PdfMergeKit.Core/Helpers/ImageLoader.cs`

- [ ] **Step 1: Write ImageLoader**

`PdfMergeKit.Core/Helpers/ImageLoader.cs`:
```csharp
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace PdfMergeKit.Core.Helpers;

public static class ImageLoader
{
    private static readonly HashSet<string> CommonExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".tif", ".webp"
    };

    public static byte[] LoadForPdfEmbedding(string filePath)
    {
        var ext = Path.GetExtension(filePath);

        if (CommonExtensions.Contains(ext))
        {
            using var image = Image.Load(filePath);
            using var ms = new MemoryStream();
            image.Save(ms, new JpegEncoder());
            return ms.ToArray();
        }

        // HEIC, SVG, and other formats via Magick.NET
        using var magickImage = new ImageMagick.MagickImage(filePath);
        magickImage.Format = ImageMagick.MagickFormat.Jpeg;
        return magickImage.ToByteArray();
    }

    public static (int Width, int Height) GetDimensions(byte[] jpegBytes)
    {
        using var image = Image.Load(jpegBytes);
        return (image.Width, image.Height);
    }
}
```

- [ ] **Step 2: Build**

```bash
dotnet build PdfMergeKit.Core/PdfMergeKit.Core.csproj
```
Expected: Build succeeds.

---

### Task 5: IImageToPdfService and ImageToPdfService

**Files:**
- Create: `PdfMergeKit.Core/Services/IImageToPdfService.cs`
- Create: `PdfMergeKit.Core/Services/ImageToPdfService.cs`
- Create: `PdfMergeKit.Core.Tests/ImageToPdfServiceTests.cs`

- [ ] **Step 1: Write interface**

`PdfMergeKit.Core/Services/IImageToPdfService.cs`:
```csharp
using PdfMergeKit.Core.Models;

namespace PdfMergeKit.Core.Services;

public interface IImageToPdfService
{
    ProcessingResult Convert(ImageMergeTask task, IProgress<int>? progress = null, CancellationToken ct = default);
    List<ProcessingResult> ConvertBatch(IEnumerable<ImageMergeTask> tasks, IProgress<int>? progress = null, CancellationToken ct = default);
}
```

- [ ] **Step 2: Write the failing test**

`PdfMergeKit.Core.Tests/ImageToPdfServiceTests.cs`:
```csharp
using PdfMergeKit.Core.Models;
using PdfMergeKit.Core.Services;

namespace PdfMergeKit.Core.Tests;

public class ImageToPdfServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly IImageToPdfService _service;

    public ImageToPdfServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"PdfMergeKit_Test_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDir);
        _service = new ImageToPdfService();
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    private string CreateTestImage(int width, int height, string fileName)
    {
        var path = Path.Combine(_tempDir, fileName);
        using var image = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(width, height);
        image.SaveAsJpeg(path);
        return path;
    }

    [Fact]
    public void Convert_CreatesPdfFromImages()
    {
        CreateTestImage(100, 100, "img1.jpg");
        CreateTestImage(200, 200, "img2.jpg");
        var outputPath = Path.Combine(_tempDir, "output.pdf");

        var task = new ImageMergeTask
        {
            FolderPath = _tempDir,
            OutputPath = outputPath,
            PageSize = PageSizeOption.Original
        };

        var result = _service.Convert(task);

        Assert.True(result.Success);
        Assert.Equal(outputPath, result.OutputPath);
        Assert.Equal(2, result.PageCount);
        Assert.True(File.Exists(outputPath));
    }

    [Fact]
    public void Convert_HandlesEmptyFolder()
    {
        var outputPath = Path.Combine(_tempDir, "output.pdf");

        var task = new ImageMergeTask
        {
            FolderPath = _tempDir,
            OutputPath = outputPath,
            PageSize = PageSizeOption.A4
        };

        var result = _service.Convert(task);

        Assert.False(result.Success);
        Assert.Contains("没有", result.ErrorMessage);
    }

    [Fact]
    public void ConvertBatch_ProcessesMultipleFolders()
    {
        var folder1 = Path.Combine(_tempDir, "folder1");
        var folder2 = Path.Combine(_tempDir, "folder2");
        Directory.CreateDirectory(folder1);
        Directory.CreateDirectory(folder2);

        using var img = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(50, 50);
        img.SaveAsJpeg(Path.Combine(folder1, "a.jpg"));
        img.SaveAsJpeg(Path.Combine(folder2, "b.jpg"));

        var tasks = new[]
        {
            new ImageMergeTask { FolderPath = folder1, OutputPath = Path.Combine(_tempDir, "out1.pdf") },
            new ImageMergeTask { FolderPath = folder2, OutputPath = Path.Combine(_tempDir, "out2.pdf") }
        };

        var results = _service.ConvertBatch(tasks);

        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.True(r.Success));
    }
}
```

- [ ] **Step 3: Run test to verify it fails**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj --filter ImageToPdfServiceTests
```
Expected: FAIL — ImageToPdfService not implemented.

- [ ] **Step 4: Write ImageToPdfService**

`PdfMergeKit.Core/Services/ImageToPdfService.cs`:
```csharp
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PdfMergeKit.Core.Helpers;
using PdfMergeKit.Core.Models;

namespace PdfMergeKit.Core.Services;

public class ImageToPdfService : IImageToPdfService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".tif", ".webp", ".svg", ".heic", ".heif"
    };

    public ProcessingResult Convert(ImageMergeTask task, IProgress<int>? progress = null, CancellationToken ct = default)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            var imageFiles = Directory.GetFiles(task.FolderPath)
                .Where(f => SupportedExtensions.Contains(Path.GetExtension(f)))
                .OrderBy(f => f, new NaturalSortComparer())
                .ToList();

            if (imageFiles.Count == 0)
                return new ProcessingResult
                {
                    Success = false,
                    ErrorMessage = "文件夹中没有支持的图片文件"
                };

            Directory.CreateDirectory(Path.GetDirectoryName(task.OutputPath)!);

            using var document = new PdfDocument();

            for (int i = 0; i < imageFiles.Count; i++)
            {
                ct.ThrowIfCancellationRequested();

                var imageBytes = ImageLoader.LoadForPdfEmbedding(imageFiles[i]);
                var page = document.AddPage();
                SetPageSize(page, imageBytes, task.PageSize);

                using var xImage = XImage.FromStream(() => new MemoryStream(imageBytes));
                using var gfx = XGraphics.FromPdfPage(page);
                gfx.DrawImage(xImage, 0, 0, page.Width, page.Height);

                progress?.Report((i + 1) * 100 / imageFiles.Count);
            }

            document.Save(task.OutputPath);
            return new ProcessingResult
            {
                Success = true,
                OutputPath = task.OutputPath,
                PageCount = imageFiles.Count
            };
        }
        catch (OperationCanceledException)
        {
            return new ProcessingResult { Success = false, ErrorMessage = "操作已取消" };
        }
        catch (Exception ex)
        {
            return new ProcessingResult { Success = false, ErrorMessage = ex.Message };
        }
    }

    public List<ProcessingResult> ConvertBatch(IEnumerable<ImageMergeTask> tasks, IProgress<int>? progress = null, CancellationToken ct = default)
    {
        var taskList = tasks.ToList();
        var results = new List<ProcessingResult>();

        for (int i = 0; i < taskList.Count; i++)
        {
            if (ct.IsCancellationRequested)
                break;

            var result = Convert(taskList[i], null, ct);
            results.Add(result);
            progress?.Report((i + 1) * 100 / taskList.Count);
        }

        return results;
    }

    private static void SetPageSize(PdfPage page, byte[] imageBytes, PageSizeOption pageSize)
    {
        if (pageSize == PageSizeOption.Original)
        {
            var (w, h) = ImageLoader.GetDimensions(imageBytes);
            page.Width = w * 72.0 / 96.0;
            page.Height = h * 72.0 / 96.0;
        }
        else
        {
            (page.Width, page.Height) = pageSize switch
            {
                PageSizeOption.A4 => (595.0, 842.0),
                PageSizeOption.Letter => (612.0, 792.0),
                PageSizeOption.Legal => (612.0, 1008.0),
                _ => (595.0, 842.0)
            };
        }
    }
}
```

- [ ] **Step 5: Run tests**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj --filter ImageToPdfServiceTests
```
Expected: 3 tests PASS.

---

### Task 6: IPdfMergeService and PdfMergeService

**Files:**
- Create: `PdfMergeKit.Core/Services/IPdfMergeService.cs`
- Create: `PdfMergeKit.Core/Services/PdfMergeService.cs`
- Create: `PdfMergeKit.Core.Tests/PdfMergeServiceTests.cs`

- [ ] **Step 1: Write interface**

`PdfMergeKit.Core/Services/IPdfMergeService.cs`:
```csharp
using PdfMergeKit.Core.Models;

namespace PdfMergeKit.Core.Services;

public interface IPdfMergeService
{
    ProcessingResult Merge(PdfMergeTask task, CancellationToken ct = default);
}
```

- [ ] **Step 2: Write the failing test**

`PdfMergeKit.Core.Tests/PdfMergeServiceTests.cs`:
```csharp
using PdfMergeKit.Core.Models;
using PdfMergeKit.Core.Services;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace PdfMergeKit.Core.Tests;

public class PdfMergeServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly IPdfMergeService _service;

    public PdfMergeServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"PdfMergeKit_Test_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDir);
        _service = new PdfMergeService();
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    private string CreatePdfWithPages(string fileName, int pageCount)
    {
        var path = Path.Combine(_tempDir, fileName);
        using var doc = new PdfDocument();
        for (int i = 0; i < pageCount; i++)
        {
            var page = doc.AddPage();
            using var gfx = XGraphics.FromPdfPage(page);
            gfx.DrawString($"Page {i + 1}",
                new XFont("Arial", 12), XBrushes.Black,
                new XRect(0, 0, page.Width, page.Height),
                XStringFormats.Center);
        }
        doc.Save(path);
        return path;
    }

    [Fact]
    public void Merge_CombinesMultiplePdfs()
    {
        var pdf1 = CreatePdfWithPages("input1.pdf", 2);
        var pdf2 = CreatePdfWithPages("input2.pdf", 3);
        var outputPath = Path.Combine(_tempDir, "merged.pdf");

        var task = new PdfMergeTask
        {
            InputPdfPaths = new List<string> { pdf1, pdf2 },
            OutputPath = outputPath
        };

        var result = _service.Merge(task);

        Assert.True(result.Success);
        Assert.Equal(5, result.PageCount);
        Assert.True(File.Exists(outputPath));
    }

    [Fact]
    public void Merge_HandlesSingleInput()
    {
        var pdf1 = CreatePdfWithPages("single.pdf", 1);
        var outputPath = Path.Combine(_tempDir, "merged_single.pdf");

        var task = new PdfMergeTask
        {
            InputPdfPaths = new List<string> { pdf1 },
            OutputPath = outputPath
        };

        var result = _service.Merge(task);

        Assert.True(result.Success);
        Assert.Equal(1, result.PageCount);
    }
}
```

- [ ] **Step 3: Run test to verify it fails**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj --filter PdfMergeServiceTests
```
Expected: FAIL — PdfMergeService not implemented.

- [ ] **Step 4: Write PdfMergeService**

`PdfMergeKit.Core/Services/PdfMergeService.cs`:
```csharp
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using PdfMergeKit.Core.Models;

namespace PdfMergeKit.Core.Services;

public class PdfMergeService : IPdfMergeService
{
    public ProcessingResult Merge(PdfMergeTask task, CancellationToken ct = default)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            using var outputDocument = new PdfDocument();

            foreach (var pdfPath in task.InputPdfPaths)
            {
                ct.ThrowIfCancellationRequested();

                using var inputDocument = PdfReader.Open(pdfPath, PdfDocumentOpenMode.Import);

                foreach (var page in inputDocument.Pages)
                {
                    ct.ThrowIfCancellationRequested();
                    outputDocument.AddPage(page);
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(task.OutputPath)!);
            outputDocument.Save(task.OutputPath);

            return new ProcessingResult
            {
                Success = true,
                OutputPath = task.OutputPath,
                PageCount = outputDocument.PageCount
            };
        }
        catch (OperationCanceledException)
        {
            return new ProcessingResult { Success = false, ErrorMessage = "操作已取消" };
        }
        catch (Exception ex)
        {
            return new ProcessingResult { Success = false, ErrorMessage = ex.Message };
        }
    }
}
```

- [ ] **Step 5: Run tests**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj --filter PdfMergeServiceTests
```
Expected: 2 tests PASS.

- [ ] **Step 6: Run all Core tests**

```bash
dotnet test PdfMergeKit.Core.Tests/PdfMergeKit.Core.Tests.csproj
```
Expected: All 9 tests PASS.

---

### Task 7: MainViewModel

**Files:**
- Create: `PdfMergeKit.UI/ViewModels/RelayCommand.cs`
- Create: `PdfMergeKit.UI/ViewModels/MainViewModel.cs`

- [ ] **Step 1: Write RelayCommand**

`PdfMergeKit.UI/ViewModels/RelayCommand.cs`:
```csharp
using System.Windows.Input;

namespace PdfMergeKit.UI.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Func<T?, bool>? _canExecute;

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke((T?)parameter) ?? true;
    public void Execute(object? parameter) => _execute((T?)parameter);
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
```

- [ ] **Step 2: Write MainViewModel**

`PdfMergeKit.UI/ViewModels/MainViewModel.cs`:
```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml;
using PdfMergeKit.Core.Models;
using PdfMergeKit.Core.Services;

namespace PdfMergeKit.UI.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly IImageToPdfService _imageService;
    private readonly IPdfMergeService _pdfService;
    private CancellationTokenSource? _cts;

    public MainViewModel()
    {
        _imageService = new ImageToPdfService();
        _pdfService = new PdfMergeService();

        SelectFoldersCommand = new RelayCommand(async () => await SelectFoldersAsync());
        SelectPdfsCommand = new RelayCommand(async () => await SelectPdfsAsync());
        BrowseOutputCommand = new RelayCommand(async () => await BrowseOutputAsync());
        StartCommand = new RelayCommand(async () => await StartProcessingAsync(), () => !IsProcessing);
        CancelCommand = new RelayCommand(Cancel, () => IsProcessing);
        SwitchToImageModeCommand = new RelayCommand(SwitchToImageMode);
        SwitchToPdfModeCommand = new RelayCommand(SwitchToPdfMode);
        ClearTasksCommand = new RelayCommand(ClearTasks);
    }

    // -- Properties --

    private bool _isImageMode = true;
    public bool IsImageMode
    {
        get => _isImageMode;
        set { _isImageMode = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsPdfMode)); }
    }
    public bool IsPdfMode => !_isImageMode;

    private PageSizeOption _selectedPageSize = PageSizeOption.Original;
    public PageSizeOption SelectedPageSize
    {
        get => _selectedPageSize;
        set { _selectedPageSize = value; OnPropertyChanged(); }
    }

    private string _outputDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    public string OutputDirectory
    {
        get => _outputDirectory;
        set { _outputDirectory = value; OnPropertyChanged(); }
    }

    private double _progress;
    public double Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(); }
    }

    private string _statusText = "就绪";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    private bool _isProcessing;
    public bool IsProcessing
    {
        get => _isProcessing;
        set { _isProcessing = value; OnPropertyChanged(); ((RelayCommand)StartCommand).RaiseCanExecuteChanged(); ((RelayCommand)CancelCommand).RaiseCanExecuteChanged(); }
    }

    public ObservableCollection<string> TaskItems { get; } = new();

    // -- Commands --

    public ICommand SelectFoldersCommand { get; }
    public ICommand SelectPdfsCommand { get; }
    public ICommand BrowseOutputCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand SwitchToImageModeCommand { get; }
    public ICommand SwitchToPdfModeCommand { get; }
    public ICommand ClearTasksCommand { get; }

    // -- Methods --

    private void SwitchToImageMode() => IsImageMode = true;
    private void SwitchToPdfMode() => IsImageMode = false;

    private void ClearTasks()
    {
        TaskItems.Clear();
        StatusText = "就绪";
    }

    private async Task SelectFoldersAsync()
    {
        // WinUI 3 folder picker - using Windows.Storage.Pickers
        var picker = new Windows.Storage.Pickers.FolderPicker();
        picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.Desktop;
        picker.FileTypeFilter.Add("*");

        // WinUI 3 requires window handle for picker
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder != null)
        {
            TaskItems.Add(folder.Path);
            StatusText = $"已添加 {TaskItems.Count} 个任务";
        }
    }

    private async Task SelectPdfsAsync()
    {
        var picker = new Windows.Storage.Pickers.FileOpenPicker();
        picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.Desktop;
        picker.FileTypeFilter.Add(".pdf");

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var files = await picker.PickMultipleFilesAsync();
        foreach (var file in files)
        {
            TaskItems.Add(file.Path);
        }
        StatusText = $"已添加 {TaskItems.Count} 个PDF文件";
    }

    private async Task BrowseOutputAsync()
    {
        var picker = new Windows.Storage.Pickers.FolderPicker();
        picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.Desktop;
        picker.FileTypeFilter.Add("*");

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder != null)
        {
            OutputDirectory = folder.Path;
        }
    }

    private async Task StartProcessingAsync()
    {
        if (TaskItems.Count == 0) return;

        IsProcessing = true;
        Progress = 0;
        StatusText = "处理中...";
        _cts = new CancellationTokenSource();

        try
        {
            if (IsImageMode)
            {
                var tasks = TaskItems.Select(folder => new ImageMergeTask
                {
                    FolderPath = folder,
                    OutputPath = Path.Combine(OutputDirectory, $"{Path.GetFileName(folder)}.pdf"),
                    PageSize = SelectedPageSize
                });

                var progress = new Progress<int>(p => Progress = p);
                var results = _imageService.ConvertBatch(tasks, progress, _cts.Token);

                var successCount = results.Count(r => r.Success);
                StatusText = $"完成: {successCount}/{results.Count} 个成功";
            }
            else
            {
                var task = new PdfMergeTask
                {
                    InputPdfPaths = TaskItems.ToList(),
                    OutputPath = Path.Combine(OutputDirectory, $"merged_{DateTime.Now:yyyyMMdd_HHmmss}.pdf")
                };

                var result = await System.Threading.Tasks.Task.Run(() => _pdfService.Merge(task, _cts.Token));

                Progress = 100;
                StatusText = result.Success
                    ? $"完成: {result.PageCount} 页 → {result.OutputPath}"
                    : $"失败: {result.ErrorMessage}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"错误: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void Cancel()
    {
        _cts?.Cancel();
        StatusText = "已取消";
    }

    // -- INotifyPropertyChanged --

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
```

- [ ] **Step 3: Build UI project**

```bash
dotnet build PdfMergeKit.UI/PdfMergeKit.UI.csproj
```
Expected: Build succeeds (may need Windows App SDK workload).

---

### Task 8: DragDropHelper

**Files:**
- Create: `PdfMergeKit.UI/Helpers/DragDropHelper.cs`

- [ ] **Step 1: Write DragDropHelper**

`PdfMergeKit.UI/Helpers/DragDropHelper.cs`:
```csharp
using Windows.Storage;
using Microsoft.UI.Xaml;

namespace PdfMergeKit.UI.Helpers;

public static class DragDropHelper
{
    public static async Task<List<string>> GetDroppedPathsAsync(DragEventArgs e)
    {
        var paths = new List<string>();

        if (e.DataView.Contains(StandardDataFormats.StorageItems))
        {
            var items = await e.DataView.GetStorageItemsAsync();
            foreach (var item in items)
            {
                if (item is StorageFolder folder)
                {
                    paths.Add(folder.Path);
                }
                else if (item is StorageFile file)
                {
                    paths.Add(file.Path);
                }
            }
        }

        return paths;
    }

    public static bool IsImageModeDrop(DragEventArgs e, bool isImageMode)
    {
        if (isImageMode)
        {
            return e.DataView.Contains(StandardDataFormats.StorageItems);
        }
        else
        {
            return e.DataView.Contains(StandardDataFormats.StorageItems);
        }
    }
}
```

- [ ] **Step 2: Build**

```bash
dotnet build PdfMergeKit.UI/PdfMergeKit.UI.csproj
```

---

### Task 9: MainWindow UI

**Files:**
- Modify: `PdfMergeKit.UI/App.xaml.cs` (expose MainWindow reference)
- Create/Modify: `PdfMergeKit.UI/Views/MainWindow.xaml`
- Create/Modify: `PdfMergeKit.UI/Views/MainWindow.xaml.cs`

- [ ] **Step 1: Update App.xaml.cs to expose MainWindow**

Read the existing `App.xaml.cs`, then modify to expose MainWindow as static:

```csharp
using Microsoft.UI.Xaml;

namespace PdfMergeKit.UI;

public partial class App : Application
{
    public static Window? MainWindow { get; private set; }

    public App()
    {
        this.InitializeComponent();
    }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        MainWindow = new Views.MainWindow();
        MainWindow.Activate();
    }
}
```

- [ ] **Step 2: Write MainWindow.xaml**

`PdfMergeKit.UI/Views/MainWindow.xaml`:
```xml
<Window x:Class="PdfMergeKit.UI.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:vm="using:PdfMergeKit.UI.ViewModels"
        mc:Ignorable="d"
        Title="PdfMergeKit" Height="600" Width="900"
        ExtendsContentIntoTitleBar="True">

    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="220" />
            <ColumnDefinition Width="*" />
        </Grid.ColumnDefinitions>

        <!-- Left Panel: Controls -->
        <StackPanel Grid.Column="0" Background="{ThemeResource CardBackgroundFillColorDefault}"
                    Padding="16" Spacing="12">

            <TextBlock Text="PdfMergeKit" FontSize="20" FontWeight="Bold" Margin="0,0,0,8" />

            <!-- Mode Toggle -->
            <TextBlock Text="功能模式" FontWeight="SemiBold" />
            <ToggleSwitch x:Name="ModeToggle" Header="图片→PDF" OffContent="PDF合并" OnContent="图片→PDF"
                          IsOn="{x:Bind ViewModel.IsImageMode, Mode=TwoWay}" />

            <!-- Page Size (visible in image mode) -->
            <StackPanel x:Name="PageSizePanel" Spacing="4">
                <TextBlock Text="页面尺寸" FontWeight="SemiBold" />
                <ComboBox x:Name="PageSizeCombo" SelectedIndex="0"
                          SelectionChanged="PageSizeCombo_SelectionChanged">
                    <ComboBoxItem>原图自适应</ComboBoxItem>
                    <ComboBoxItem>A4</ComboBoxItem>
                    <ComboBoxItem>Letter</ComboBoxItem>
                    <ComboBoxItem>Legal</ComboBoxItem>
                </ComboBox>
            </StackPanel>

            <!-- Output Directory -->
            <StackPanel Spacing="4">
                <TextBlock Text="输出目录" FontWeight="SemiBold" />
                <TextBlock Text="{x:Bind ViewModel.OutputDirectory, Mode=OneWay}"
                           TextWrapping="Wrap" FontSize="11" Opacity="0.7" />
                <Button Content="浏览..." Command="{x:Bind ViewModel.BrowseOutputCommand}" />
            </StackPanel>

            <!-- Add Buttons -->
            <StackPanel Spacing="8" Margin="0,12,0,0">
                <Button x:Name="AddFoldersBtn" Content="添加文件夹" Height="36"
                        Command="{x:Bind ViewModel.SelectFoldersCommand}"
                        Visibility="{x:Bind ViewModel.IsImageMode, Mode=OneWay}" />
                <Button x:Name="AddPdfsBtn" Content="添加PDF文件" Height="36"
                        Command="{x:Bind ViewModel.SelectPdfsCommand}"
                        Visibility="{x:Bind ViewModel.IsPdfMode, Mode=OneWay}" />
                <Button Content="清空列表" Height="36"
                        Command="{x:Bind ViewModel.ClearTasksCommand}" />
            </StackPanel>

            <!-- Action Buttons -->
            <StackPanel Spacing="8" Margin="0,12,0,0">
                <Button x:Name="StartBtn" Content="开始处理" Height="40"
                        Style="{StaticResource AccentButtonStyle}"
                        Command="{x:Bind ViewModel.StartCommand}" />
                <Button x:Name="CancelBtn" Content="取消" Height="32"
                        Command="{x:Bind ViewModel.CancelCommand}"
                        Visibility="{x:Bind ViewModel.IsProcessing, Mode=OneWay}" />
            </StackPanel>
        </StackPanel>

        <!-- Right Panel: Drop Zone + Task List -->
        <Grid Grid.Column="1" Padding="24" RowDefinitions="*, Auto, Auto">
            <!-- Drop Zone -->
            <Border x:Name="DropZone" Grid.Row="0"
                    BorderThickness="2" BorderBrush="{ThemeResource AccentFillColorDefaultBrush}"
                    CornerRadius="8" Background="Transparent"
                    AllowDrop="True"
                    DragOver="DropZone_DragOver"
                    Drop="DropZone_Drop">
                <StackPanel VerticalAlignment="Center" HorizontalAlignment="Center" Spacing="8">
                    <TextBlock Text="&#x1F4C2;" FontSize="48" HorizontalAlignment="Center" />
                    <TextBlock x:Name="DropHint" Text="拖拽文件夹到此处"
                               FontSize="16" HorizontalAlignment="Center" Opacity="0.6" />
                    <TextBlock Text="或使用左侧按钮选择文件"
                               FontSize="12" HorizontalAlignment="Center" Opacity="0.4" />
                </StackPanel>
            </Border>

            <!-- Progress Bar -->
            <StackPanel Grid.Row="1" Margin="0,12,0,4" Spacing="4">
                <ProgressBar Value="{x:Bind ViewModel.Progress, Mode=OneWay}" Minimum="0" Maximum="100"
                             Height="6" />
                <TextBlock Text="{x:Bind ViewModel.StatusText, Mode=OneWay}"
                           FontSize="12" Opacity="0.7" />
            </StackPanel>

            <!-- Task List -->
            <ScrollViewer Grid.Row="2" MaxHeight="180">
                <ItemsRepeater ItemsSource="{x:Bind ViewModel.TaskItems, Mode=OneWay}">
                    <ItemsRepeater.ItemTemplate>
                        <DataTemplate x:DataType="x:String">
                            <Border Background="{ThemeResource CardBackgroundFillColorDefault}"
                                    CornerRadius="4" Padding="8,4" Margin="0,0,0,4">
                                <TextBlock Text="{x:Bind}" FontSize="12"
                                           TextTrimming="CharacterEllipsis" />
                            </Border>
                        </DataTemplate>
                    </ItemsRepeater.ItemTemplate>
                </ItemsRepeater>
            </ScrollViewer>
        </Grid>
    </Grid>
</Window>
```

- [ ] **Step 3: Write MainWindow.xaml.cs**

`PdfMergeKit.UI/Views/MainWindow.xaml.cs`:
```csharp
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PdfMergeKit.Core.Models;
using PdfMergeKit.UI.Helpers;
using PdfMergeKit.UI.ViewModels;

namespace PdfMergeKit.UI.Views;

public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; }

    public MainWindow()
    {
        this.InitializeComponent();
        ViewModel = new MainViewModel();

        ViewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ViewModel.IsImageMode))
                UpdateDropHint();
            if (e.PropertyName == nameof(ViewModel.IsProcessing))
                UpdatePageSizeVisibility();
        };

        UpdateDropHint();
    }

    private void UpdateDropHint()
    {
        DropHint.Text = ViewModel.IsImageMode
            ? "拖拽文件夹到此处"
            : "拖拽PDF文件到此处";
    }

    private void UpdatePageSizeVisibility()
    {
        PageSizePanel.Visibility = ViewModel.IsImageMode && !ViewModel.IsProcessing
            ? Visibility.Visible : Visibility.Collapsed;
    }

    private void PageSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ViewModel.SelectedPageSize = PageSizeCombo.SelectedIndex switch
        {
            0 => PageSizeOption.Original,
            1 => PageSizeOption.A4,
            2 => PageSizeOption.Letter,
            3 => PageSizeOption.Legal,
            _ => PageSizeOption.Original
        };
    }

    private void DropZone_DragOver(object sender, DragEventArgs e)
    {
        e.AcceptedOperation = Windows.ApplicationModel.DataTransfer.DataPackageOperation.Copy;
        e.DragUIOverride.Caption = ViewModel.IsImageMode
            ? "释放以添加文件夹" : "释放以添加PDF文件";
        e.DragUIOverride.IsCaptionVisible = true;
    }

    private async void DropZone_Drop(object sender, DragEventArgs e)
    {
        var paths = await DragDropHelper.GetDroppedPathsAsync(e);

        if (ViewModel.IsImageMode)
        {
            foreach (var path in paths)
            {
                if (Directory.Exists(path) && !ViewModel.TaskItems.Contains(path))
                    ViewModel.TaskItems.Add(path);
            }
        }
        else
        {
            foreach (var path in paths)
            {
                if (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                    && !ViewModel.TaskItems.Contains(path))
                    ViewModel.TaskItems.Add(path);
            }
        }

        ViewModel.StatusText = $"已添加 {ViewModel.TaskItems.Count} 个任务";
    }
}
```

- [ ] **Step 4: Build**

```bash
dotnet build PdfMergeKit.UI/PdfMergeKit.UI.csproj
```
Expected: Build succeeds.

---

### Task 10: Integration verification

- [ ] **Step 1: Run all tests**

```bash
dotnet test
```
Expected: All 9 tests PASS.

- [ ] **Step 2: Verify solution builds**

```bash
dotnet build
```
Expected: All 3 projects build successfully.

- [ ] **Step 3: Launch app for manual smoke test**

```bash
dotnet run --project PdfMergeKit.UI/PdfMergeKit.UI.csproj
```
Manual verification:
1. Drag a folder with images onto the drop zone → appears in task list
2. Select page size → click start → PDF created in output directory
3. Switch to PDF merge mode → select multiple PDFs → merge → verify output
4. Verify progress bar updates during processing
5. Test cancel button during processing
