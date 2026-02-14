using System;
using System.Windows;
using System.Windows.Controls;

namespace LibrarySystem
{
    public partial class GenreManagementWindow : Window
    {
        private readonly IGenreService _genreService;

        public GenreManagementWindow(IGenreService genreService)
        {
            InitializeComponent();
            _genreService = genreService ?? throw new ArgumentNullException(nameof(genreService));
            LoadGenres();
        }

        private void LoadGenres()
        {
            try
            {
                GenresGrid.ItemsSource = null;
                GenresGrid.ItemsSource = _genreService.GetAllGenres();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки жанров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            var editorWindow = new GenreEditorWindow(_genreService);
            if (editorWindow.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void EditGenre_Click(object sender, RoutedEventArgs e)
        {
            var selectedGenre = GenresGrid.SelectedItem as Genre;
            if (selectedGenre == null)
            {
                MessageBox.Show("Выберите жанр для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editorWindow = new GenreEditorWindow(_genreService, selectedGenre);
            if (editorWindow.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            var selectedGenre = GenresGrid.SelectedItem as Genre;
            if (selectedGenre == null)
            {
                MessageBox.Show("Выберите жанр для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedGenre.Books != null && selectedGenre.Books.Count > 0)
            {
                var result = MessageBox.Show(
                    $"В жанре '{selectedGenre.Name}' есть {selectedGenre.Books.Count} книг(и).\n" +
                    $"При удалении жанра все книги также будут удалены!\n\n" +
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
                    $"Вы уверены, что хотите удалить жанр '{selectedGenre.Name}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);

                if (result == MessageBoxResult.No)
                    return;
            }

            try
            {
                _genreService.DeleteGenre(selectedGenre.Id);
                MessageBox.Show($"Жанр '{selectedGenre.Name}' успешно удалён", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadGenres();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления жанра: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}