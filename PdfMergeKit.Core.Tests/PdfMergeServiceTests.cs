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
