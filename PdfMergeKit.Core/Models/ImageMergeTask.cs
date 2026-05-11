namespace PdfMergeKit.Core.Models;

public class ImageMergeTask
{
    public string FolderPath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public PageSizeOption PageSize { get; set; } = PageSizeOption.Original;
}
