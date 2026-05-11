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
