using System;
using System.Windows;

namespace LibrarySystem
{
    public partial class GenreEditorWindow : Window
    {
        private readonly IGenreService _genreService;
        private readonly Genre _genreToEdit;

        public GenreEditorWindow(IGenreService genreService, Genre genre = null)
        {
            InitializeComponent();
            _genreService = genreService ?? throw new ArgumentNullException(nameof(genreService));
            _genreToEdit = genre;
            SetupUI();
        }

        private void SetupUI()
        {
            if (_genreToEdit != null)
            {
                Title = "Редактирование жанра";
                TitleText.Text = $"Редактирование: {_genreToEdit.Name}";
                NameBox.Text = _genreToEdit.Name?.Trim() ?? "";
                DescriptionBox.Text = _genreToEdit.Description?.Trim() ?? "";
            }
            else
            {
                Title = "Добавление жанра";
                TitleText.Text = "Добавление нового жанра";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Название жанра не может быть пустым", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return;
            }

            try
            {
                var genre = _genreToEdit ?? new Genre();
                genre.Name = NameBox.Text.Trim();
                genre.Description = DescriptionBox.Text.Trim();

                if (_genreToEdit == null)
                    _genreService.AddGenre(genre);
                else
                    _genreService.UpdateGenre(genre);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}