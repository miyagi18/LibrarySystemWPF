using System;
using System.Windows;
using System.Windows.Controls;

namespace LibrarySystem
{
    public partial class AuthorManagementWindow : Window
    {
        private readonly IAuthorService _authorService;

        public AuthorManagementWindow(IAuthorService authorService)
        {
            InitializeComponent();
            _authorService = authorService ?? throw new ArgumentNullException(nameof(authorService));
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            try
            {
                AuthorsGrid.ItemsSource = null;
                AuthorsGrid.ItemsSource = _authorService.GetAllAuthors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки авторов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var editorWindow = new AuthorEditorWindow(_authorService);
            if (editorWindow.ShowDialog() == true)
            {
                LoadAuthors();
            }
        }

        private void EditAuthor_Click(object sender, RoutedEventArgs e)
        {
            var selectedAuthor = AuthorsGrid.SelectedItem as Author;
            if (selectedAuthor == null)
            {
                MessageBox.Show("Выберите автора для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editorWindow = new AuthorEditorWindow(_authorService, selectedAuthor);
            if (editorWindow.ShowDialog() == true)
            {
                LoadAuthors();
            }
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            var selectedAuthor = AuthorsGrid.SelectedItem as Author;
            if (selectedAuthor == null)
            {
                MessageBox.Show("Выберите автора для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedAuthor.Books != null && selectedAuthor.Books.Count > 0)
            {
                var result = MessageBox.Show(
                    $"У автора '{selectedAuthor.FullName}' есть {selectedAuthor.Books.Count} книг(и) в библиотеке.\n" +
                    $"При удалении автора все его книги также будут удалены!\n\n" +
                    $"Вы уверены, что хотите продолжить?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

                if (result == MessageBoxResult.No)
                    return;
            }
            else
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить автора '{selectedAuthor.FullName}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);

                if (result == MessageBoxResult.No)
                    return;
            }

            try
            {
                _authorService.DeleteAuthor(selectedAuthor.Id);
                MessageBox.Show($"Автор '{selectedAuthor.FullName}' успешно удалён", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAuthors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления автора: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}