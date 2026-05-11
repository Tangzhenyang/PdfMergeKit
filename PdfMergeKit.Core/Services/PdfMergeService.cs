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
