using System.IO;
using Microsoft.Win32;
using System.Text;
using System.Windows;

namespace NotePazMain
{
    public partial class MainWindow : Window
    {
        private string _currentFilePath = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MenuItem_Click_New_Open_File(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Открыть текстовый файл";
            dialog.DefaultExt = ".txt";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                try
                {
                    _currentFilePath = dialog.FileName;
                    // Читаем весь текст из файла и помещаем в TextBox
                    string fileContent = File.ReadAllText(_currentFilePath, Encoding.UTF8);
                    TextEditor.Text = fileContent;

                    // Обновляем заголовок окна
                    this.Title = $"NotePaz - {Path.GetFileName(_currentFilePath)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void MenuItem_Click_Save_File(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                // Если файл еще не сохранен, вызываем "Сохранить как"
                MenuItem_Click_SaveAs_File(sender, e);
            }
            else
            {
                try
                {
                    File.WriteAllText(_currentFilePath, TextEditor.Text, Encoding.UTF8);
                    MessageBox.Show("Файл сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void MenuItem_Click_SaveAs_File(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog();
            dialog.Title = "Сохранить файл";
            dialog.FileName = "Новый_документ.txt";
            dialog.DefaultExt = ".txt";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                try
                {
                    _currentFilePath = dialog.FileName;
                    File.WriteAllText(_currentFilePath, TextEditor.Text, Encoding.UTF8);
                    this.Title = $"NotePaz - {Path.GetFileName(_currentFilePath)}";
                    MessageBox.Show("Файл сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}