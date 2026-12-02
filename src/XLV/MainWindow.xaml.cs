using System.Windows;
using XLV.ViewModels;

namespace XLV;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;

        Loaded += (_, _) => _vm.RefreshCommand.Execute(null);
        Closing += (_, _) => _vm.Shutdown();
        StateChanged += (_, _) =>
            Root.Margin = WindowState == WindowState.Maximized ? new Thickness(7) : new Thickness(0);
        LogBox.TextChanged += (_, _) => LogBox.ScrollToEnd();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
