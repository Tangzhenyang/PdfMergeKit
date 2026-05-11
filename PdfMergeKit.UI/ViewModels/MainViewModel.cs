using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using PdfMergeKit.Core.Models;
using PdfMergeKit.Core.Services;
using PdfMergeKit.UI.Helpers;

namespace PdfMergeKit.UI.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly IImageToPdfService _imageService;
    private readonly IPdfMergeService _pdfService;
    private CancellationTokenSource? _cts;

    public MainViewModel()
    {
        _imageService = new ImageToPdfService();
        _pdfService = new PdfMergeService();

        SelectFoldersCommand = new RelayCommand(SelectFolders);
        SelectPdfsCommand = new RelayCommand(SelectPdfs);
        BrowseOutputCommand = new RelayCommand(BrowseOutput);
        StartCommand = new RelayCommand(async () => await StartProcessingAsync(), () => !IsProcessing);
        CancelCommand = new RelayCommand(Cancel, () => IsProcessing);
        ClearTasksCommand = new RelayCommand(ClearTasks);
        RemoveTaskCommand = new RelayCommand<TaskItem>(RemoveTask);
    }

    // -- Properties --

    private bool _isImageMode = true;
    public bool IsImageMode
    {
        get => _isImageMode;
        set { _isImageMode = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsPdfMode)); }
    }
    public bool IsPdfMode
    {
        get => !_isImageMode;
        set => IsImageMode = !value;
    }

    private PageSizeOption _selectedPageSize = PageSizeOption.Original;
    public PageSizeOption SelectedPageSize
    {
        get => _selectedPageSize;
        set { _selectedPageSize = value; OnPropertyChanged(); }
    }

    private string _outputDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    public string OutputDirectory
    {
        get => _outputDirectory;
        set { _outputDirectory = value; OnPropertyChanged(); }
    }

    private double _progress;
    public double Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(); }
    }

    private string _statusText = "就绪";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    private bool _isProcessing;
    public bool IsProcessing
    {
        get => _isProcessing;
        set
        {
            _isProcessing = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsNotProcessing));
            ((RelayCommand)StartCommand).RaiseCanExecuteChanged();
            ((RelayCommand)CancelCommand).RaiseCanExecuteChanged();
        }
    }
    public bool IsNotProcessing => !_isProcessing;

    public ObservableCollection<TaskItem> TaskItems { get; } = new();

    // -- Commands --

    public ICommand SelectFoldersCommand { get; }
    public ICommand SelectPdfsCommand { get; }
    public ICommand BrowseOutputCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand ClearTasksCommand { get; }
    public ICommand RemoveTaskCommand { get; }

    // -- Methods --

    private void ClearTasks()
    {
        foreach (var item in TaskItems)
            item.IsCompleted = false;
        TaskItems.Clear();
        Progress = 0;
        StatusText = "就绪";
    }

    private void RemoveTask(TaskItem? item)
    {
        if (item != null)
        {
            TaskItems.Remove(item);
            StatusText = $"已移除，剩余 {TaskItems.Count} 个任务";
        }
    }

    private void SelectFolders()
    {
        var owner = Application.Current.MainWindow;
        var path = FolderPicker.ShowDialog(owner, "选择包含图片的文件夹");
        if (path != null)
        {
            TaskItems.Add(new TaskItem { Path = path });
            StatusText = $"已添加 {TaskItems.Count} 个任务";
        }
    }

    private void SelectPdfs()
    {
        var dialog = new OpenFileDialog
        {
            Title = "选择PDF文件",
            Filter = "PDF文件 (*.pdf)|*.pdf",
            Multiselect = true
        };

        if (dialog.ShowDialog() == true)
        {
            foreach (var path in dialog.FileNames)
            {
                TaskItems.Add(new TaskItem { Path = path });
            }
            StatusText = $"已添加 {TaskItems.Count} 个PDF文件";
        }
    }

    private void BrowseOutput()
    {
        var owner = Application.Current.MainWindow;
        var path = FolderPicker.ShowDialog(owner, "选择输出目录");
        if (path != null)
        {
            OutputDirectory = path;
        }
    }

    private async Task StartProcessingAsync()
    {
        if (TaskItems.Count == 0) return;

        IsProcessing = true;
        Progress = 0;
        StatusText = "处理中...";
        _cts = new CancellationTokenSource();
        CommandManager.InvalidateRequerySuggested();

        // Reset completion status
        foreach (var item in TaskItems)
            item.IsCompleted = false;

        try
        {
            if (IsImageMode)
            {
                var itemList = TaskItems.ToList();
                var tasks = itemList.Select(item => new ImageMergeTask
                {
                    FolderPath = item.Path,
                    OutputPath = Path.Combine(OutputDirectory, $"{Path.GetFileName(item.Path)}.pdf"),
                    PageSize = SelectedPageSize
                }).ToList();

                var progress = new Progress<int>(p => Progress = p);
                var results = _imageService.ConvertBatch(tasks, progress, _cts.Token);

                for (int i = 0; i < results.Count && i < itemList.Count; i++)
                {
                    itemList[i].IsCompleted = results[i].Success;
                }

                var successCount = results.Count(r => r.Success);
                StatusText = $"完成: {successCount}/{results.Count} 个成功";
            }
            else
            {
                var task = new PdfMergeTask
                {
                    InputPdfPaths = TaskItems.Select(t => t.Path).ToList(),
                    OutputPath = Path.Combine(OutputDirectory, $"merged_{DateTime.Now:yyyyMMdd_HHmmss}.pdf")
                };

                var result = await Task.Run(() => _pdfService.Merge(task, _cts.Token));

                if (result.Success)
                {
                    foreach (var item in TaskItems)
                        item.IsCompleted = true;
                }

                Progress = 100;
                StatusText = result.Success
                    ? $"完成: {result.PageCount} 页 → {result.OutputPath}"
                    : $"失败: {result.ErrorMessage}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"错误: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void Cancel()
    {
        _cts?.Cancel();
        StatusText = "已取消";
    }

    // -- INotifyPropertyChanged --

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
