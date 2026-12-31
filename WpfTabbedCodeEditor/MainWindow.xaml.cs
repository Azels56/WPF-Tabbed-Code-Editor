using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml;

namespace WpfTabbedCodeEditor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static bool Move;
        private readonly OpenFileDialog openFileDialog;
        private readonly IHighlightingDefinition luaHighlighting;
        private const string ScriptsFolder = "./scripts";

        public MainWindow()
        {
            InitializeComponent();

            luaHighlighting = LoadLuaHighlighting("./Lua.xshd");
            AddNewEditorTab();

            openFileDialog = new OpenFileDialog
            {
                Title = "Load Script from File",
                Filter = "Script Files (*.lua;*.txt)|*.lua;*.txt|All Files (*.*)|*.*"
            };

            LoadOptionalLogo();
            RefreshScriptList();
        }

        private IHighlightingDefinition LoadLuaHighlighting(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                using (StreamReader stream = new StreamReader(path))
                using (XmlTextReader reader = new XmlTextReader(stream))
                {
                    return HighlightingLoader.Load(reader, HighlightingManager.Instance);
                }
            }
            catch
            {
                return null;
            }
        }

        private void LoadOptionalLogo()
        {
            string[] candidates =
            {
                "./Resources/Logo.gif",
                "./Resources/Logo.png",
                "./Resources/Logo.jpg",
                "./Resources/Logo.ico"
            };

            foreach (string path in candidates)
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                try
                {
                    if (path.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
                    {
                        logo2.Source = new Uri(path, UriKind.RelativeOrAbsolute);
                    }
                    else
                    {
                        logo.Source = new ImageSourceConverter().ConvertFromString(path) as ImageSource;
                    }
                    break;
                }
                catch
                {
                    // Ignore invalid optional logo assets
                }
            }
        }

        private void RefreshScriptList()
        {
            listBox1.Items.Clear();

            if (!Directory.Exists(ScriptsFolder))
            {
                Directory.CreateDirectory(ScriptsFolder);
            }

            foreach (string file in Directory.GetFiles(ScriptsFolder, "*.*"))
            {
                listBox1.Items.Add(System.IO.Path.GetFileName(file));
            }
        }

        private TabItem AddNewEditorTab()
        {
            TextEditor editor = new TextEditor
            {
                WordWrap = false,
                ShowLineNumbers = true,
                Background = new SolidColorBrush(Colors.Transparent),
                Foreground = new SolidColorBrush(Color.FromRgb(80, 151, 232)),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                LineNumbersForeground = new SolidColorBrush(Color.FromRgb(212, 50, 101)),
                Margin = new Thickness(0.0, 0.0, 2.0, 2.0),
                FontFamily = new FontFamily("Consolas"),
                SyntaxHighlighting = luaHighlighting
            };

            editor.Options.EnableEmailHyperlinks = false;
            editor.Options.EnableHyperlinks = false;
            editor.Options.AllowScrollBelowDocument = true;

            Line separator = new Line
            {
                Stretch = Stretch.Fill,
                Margin = new Thickness(2.0, 0.0, 6.0, 0.0),
                StrokeThickness = 1.0
            };

            separator.SetBinding(Shape.StrokeProperty, new Binding("LineNumbersForeground")
            {
                Source = editor
            });

            if (editor.TextArea.LeftMargins.Count > 1)
            {
                editor.TextArea.LeftMargins.RemoveAt(1);
                editor.TextArea.LeftMargins.Insert(1, separator);
            }

            editor.TextArea.TextView.ElementGenerators.Add(new AvalonLines());

            Grid container = new Grid();
            container.Children.Add(editor);

            TabItem newTab = new TabItem
            {
                Style = TryFindResource("Tab") as Style,
                Header = "Tab" + (TabControl1.Items.Count + 1),
                AllowDrop = true,
                Content = container
            };

            TabControl1.Items.Add(newTab);
            TabControl1.SelectedItem = newTab;
            return newTab;
        }

        private TextEditor GetActiveEditor()
        {
            TabItem selectedTab = TabControl1.SelectedItem as TabItem;
            Grid grid = selectedTab?.Content as Grid;
            if (grid == null)
            {
                return null;
            }

            foreach (UIElement child in grid.Children)
            {
                TextEditor editor = child as TextEditor;
                if (editor != null)
                {
                    return editor;
                }
            }

            return null;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left && !Move)
            {
                DragMove();
            }
        }

        private void runButton_Click(object sender, RoutedEventArgs e)
        {
            TextEditor editor = GetActiveEditor();
            if (editor != null)
            {
                // Hook your custom run/evaluation logic here using editor.Text
            }
        }

        private void clearButton_Click(object sender, RoutedEventArgs e)
        {
            TextEditor editor = GetActiveEditor();
            if (editor != null)
            {
                editor.Text = string.Empty;
            }
        }

        private void openFileButton_Click(object sender, RoutedEventArgs e)
        {
            TextEditor editor = GetActiveEditor();
            if (editor != null && openFileDialog.ShowDialog() == true)
            {
                editor.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        private void runFileButton_Click(object sender, RoutedEventArgs e)
        {
            if (openFileDialog.ShowDialog() == true)
            {
                // Hook your custom file execution logic here using File.ReadAllText(openFileDialog.FileName)
            }
        }

        private void saveFileButton_Click(object sender, RoutedEventArgs e)
        {
            TextEditor editor = GetActiveEditor();
            if (editor == null)
            {
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Script Files (*.lua;*.txt)|*.lua;*.txt|All Files (*.*)|*.*",
                FileName = string.Empty
            };

            if (saveDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveDialog.FileName, editor.Text);
            }
        }

        private void optionsButton_Click(object sender, RoutedEventArgs e)
        {
            // Hook your options panel logic here
        }

        private void connectButton_Click(object sender, RoutedEventArgs e)
        {
            // Hook your connection/backend logic here
        }

        private void templatesButton_Click(object sender, RoutedEventArgs e)
        {
            // Hook your templates browser logic here
        }

        private void miniButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void closeButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void RunItem_Click(object sender, RoutedEventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                return;
            }

            // Hook your custom file runner here using System.IO.Path.Combine(ScriptsFolder, listBox1.SelectedItem.ToString())
        }

        private void LoadItem_Click(object sender, RoutedEventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                return;
            }

            TextEditor editor = GetActiveEditor();
            if (editor == null)
            {
                return;
            }

            try
            {
                string filePath = System.IO.Path.Combine(ScriptsFolder, listBox1.SelectedItem.ToString());
                if (File.Exists(filePath))
                {
                    editor.Text = File.ReadAllText(filePath);
                }
            }
            catch
            {
                // Ignore read errors
            }
        }

        private void RefreshItem_Click(object sender, RoutedEventArgs e)
        {
            RefreshScriptList();
        }

        private void Rename_Click(object sender, RoutedEventArgs e)
        {
            TabItem selectedTab = TabControl1.SelectedItem as TabItem;
            string newTitle = tbCustomDataRange.Text?.Trim();
            if (selectedTab != null && !string.IsNullOrEmpty(newTitle))
            {
                selectedTab.Header = newTitle;
                tbCustomDataRange.Text = string.Empty;
            }
        }

        private void RemoveTabs_Click(object sender, RoutedEventArgs e)
        {
            if (TabControl1.SelectedItem != null)
            {
                TabControl1.Items.Remove(TabControl1.SelectedItem);
            }
        }

        private void AddTab_Click(object sender, RoutedEventArgs e)
        {
            AddNewEditorTab();
        }
    }
}
