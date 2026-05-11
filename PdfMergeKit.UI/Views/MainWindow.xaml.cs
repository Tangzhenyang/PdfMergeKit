using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using PdfMergeKit.Core.Models;
using PdfMergeKit.UI.ViewModels;

namespace PdfMergeKit.UI.Views;

public sealed partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private bool _isDarkTheme = true;

    private const int WM_NCHITTEST = 0x0084;
    private const int HTLEFT = 10, HTRIGHT = 11, HTTOP = 12;
    private const int HTTOPLEFT = 13, HTTOPRIGHT = 14;
    private const int HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17;
    private const int HTCLIENT = 1;
    private const int RESIZE_BORDER = 8;

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var source = PresentationSource.FromVisual(this) as HwndSource;
        source?.AddHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_NCHITTEST && WindowState == WindowState.Normal)
        {
            var mouse = PointFromScreen(new Point(
                (int)lParam & 0xFFFF,
                ((int)lParam >> 16) & 0xFFFF));
            var w = ActualWidth;
            var h = ActualHeight;

            if (mouse.X <= RESIZE_BORDER && mouse.Y <= RESIZE_BORDER)
                { handled = true; return (IntPtr)HTTOPLEFT; }
            if (mouse.X >= w - RESIZE_BORDER && mouse.Y <= RESIZE_BORDER)
                { handled = true; return (IntPtr)HTTOPRIGHT; }
            if (mouse.X <= RESIZE_BORDER && mouse.Y >= h - RESIZE_BORDER)
                { handled = true; return (IntPtr)HTBOTTOMLEFT; }
            if (mouse.X >= w - RESIZE_BORDER && mouse.Y >= h - RESIZE_BORDER)
                { handled = true; return (IntPtr)HTBOTTOMRIGHT; }
            if (mouse.Y <= RESIZE_BORDER)
                { handled = true; return (IntPtr)HTTOP; }
            if (mouse.Y >= h - RESIZE_BORDER)
                { handled = true; return (IntPtr)HTBOTTOM; }
            if (mouse.X <= RESIZE_BORDER)
                { handled = true; return (IntPtr)HTLEFT; }
            if (mouse.X >= w - RESIZE_BORDER)
                { handled = true; return (IntPtr)HTRIGHT; }
        }
        return IntPtr.Zero;
    }

    public MainWindow()
    {
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        InitializeComponent();

        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.IsImageMode))
                UpdateDropHint();
        };
    }

    private void UpdateDropHint()
    {
        DropHint.Text = _viewModel.IsImageMode
            ? "拖拽文件夹到此处"
            : "拖拽 PDF 文件到此处";
    }

    private void PageSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedPageSize = PageSizeCombo.SelectedIndex switch
        {
            0 => PageSizeOption.Original,
            1 => PageSizeOption.A4,
            2 => PageSizeOption.Letter,
            3 => PageSizeOption.Legal,
            _ => PageSizeOption.Original
        };
    }

    // --- Theme Toggle ---

    private void ThemeBtn_Click(object sender, RoutedEventArgs e)
    {
        _isDarkTheme = !_isDarkTheme;
        var rd = (ResourceDictionary)Resources;
        rd.MergedDictionaries.Clear();
        rd.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri(_isDarkTheme ? "/Themes/DarkTheme.xaml" : "/Themes/LightTheme.xaml",
                             UriKind.Relative)
        });
        ThemeBtn.Content = _isDarkTheme ? "☀" : "☽";
        ThemeBtn.ToolTip = _isDarkTheme ? "切换亮色主题" : "切换暗色主题";
    }

    // --- Title Bar ---

    private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private void MinimizeBtn_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeBtn_Click(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Normal)
        {
            WindowState = WindowState.Maximized;
            MaximizeBtn.Content = "";
        }
        else
        {
            WindowState = WindowState.Normal;
            MaximizeBtn.Content = "";
        }
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    // --- Drag & Drop ---

    private void DropZone_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            DropZone.BorderBrush = (Brush)Resources["DropBorderActive"];
            DropZone.Background = (Brush)Resources["DropBgActive"];
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
    }

    private void DropZone_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
            e.Effects = DragDropEffects.Copy;
        else
            e.Effects = DragDropEffects.None;
        e.Handled = true;
    }

    private void DropZone_DragLeave(object sender, DragEventArgs e)
    {
        DropZone.BorderBrush = (Brush)Resources["DropBorderIdle"];
        DropZone.Background = (Brush)Resources["DropBgIdle"];
    }

    private void DropZone_Drop(object sender, DragEventArgs e)
    {
        DropZone.BorderBrush = (Brush)Resources["DropBorderIdle"];
        DropZone.Background = (Brush)Resources["DropBgIdle"];

        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            return;

        var paths = (string[])e.Data.GetData(DataFormats.FileDrop);

        if (_viewModel.IsImageMode)
        {
            foreach (var path in paths)
            {
                if (Directory.Exists(path) && !_viewModel.TaskItems.Any(t => t.Path == path))
                    _viewModel.TaskItems.Add(new TaskItem { Path = path });
            }
        }
        else
        {
            foreach (var path in paths)
            {
                if (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                    && !_viewModel.TaskItems.Any(t => t.Path == path))
                    _viewModel.TaskItems.Add(new TaskItem { Path = path });
            }
        }

        _viewModel.StatusText = $"已添加 {_viewModel.TaskItems.Count} 个任务";
    }
}
