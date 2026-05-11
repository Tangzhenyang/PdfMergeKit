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
