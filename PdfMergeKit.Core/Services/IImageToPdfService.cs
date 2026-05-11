using PdfMergeKit.Core.Models;

namespace PdfMergeKit.Core.Services;

public interface IImageToPdfService
{
    ProcessingResult Convert(ImageMergeTask task, IProgress<int>? progress = null, CancellationToken ct = default);
    List<ProcessingResult> ConvertBatch(IEnumerable<ImageMergeTask> tasks, IProgress<int>? progress = null, CancellationToken ct = default);
}
