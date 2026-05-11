using PdfMergeKit.Core.Models;
using PdfMergeKit.Core.Services;
using SixLabors.ImageSharp;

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
