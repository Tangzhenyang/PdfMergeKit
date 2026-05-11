namespace PdfMergeKit.Core.Models;

public class ProcessingResult
{
    public bool Success { get; set; }
    public string OutputPath { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public int PageCount { get; set; }
}
