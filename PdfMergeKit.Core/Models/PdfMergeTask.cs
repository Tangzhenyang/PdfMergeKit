namespace PdfMergeKit.Core.Models;

public class PdfMergeTask
{
    public List<string> InputPdfPaths { get; set; } = [];
    public string OutputPath { get; set; } = string.Empty;
}
