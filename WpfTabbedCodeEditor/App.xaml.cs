using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfTabbedCodeEditor
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
        }

        private void closeButton_Click(object sender, RoutedEventArgs e)
        {
            DependencyObject current = sender as DependencyObject;
            TabItem targetTab = null;

            while (current != null && targetTab == null)
            {
                current = VisualTreeHelper.GetParent(current);
                targetTab = current as TabItem;
            }

            foreach (Window window in Application.Current.Windows)
            {
                MainWindow mainWindow = window as MainWindow;
                if (mainWindow != null)
                {
                    object itemToRemove = targetTab ?? mainWindow.TabControl1.SelectedItem;
                    if (itemToRemove != null)
                    {
                        mainWindow.TabControl1.Items.Remove(itemToRemove);
                    }
                    break;
                }
            }
        }
    }
}
