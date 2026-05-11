using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PdfMergeKit.UI.ViewModels;

public class TaskItem : INotifyPropertyChanged
{
    public string Path { get; set; } = string.Empty;

    private bool _isCompleted;
    public bool IsCompleted
    {
        get => _isCompleted;
        set { _isCompleted = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
