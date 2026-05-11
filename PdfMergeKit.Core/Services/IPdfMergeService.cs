using PdfMergeKit.Core.Models;

namespace PdfMergeKit.Core.Services;

public interface IPdfMergeService
{
    ProcessingResult Merge(PdfMergeTask task, CancellationToken ct = default);
}
