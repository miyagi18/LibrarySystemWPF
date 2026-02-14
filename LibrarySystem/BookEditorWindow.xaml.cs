using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LibrarySystem
{
    public partial class BookEditorWindow : Window
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly IGenreService _genreService;
        private readonly Book _bookToEdit;

        public BookEditorWindow(IBookService bookService, IAuthorService authorService,
                                IGenreService genreService, Book book = null)
        {
            InitializeComponent();
            _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
            _authorService = authorService ?? throw new ArgumentNullException(nameof(authorService));
            _genreService = genreService ?? throw new ArgumentNullException(nameof(genreService));
            _bookToEdit = book;

            LoadAuthors();
            LoadGenres();
            SetupUI();
        }

        private void LoadAuthors()
        {
            var authors = _authorService.GetAllAuthors();
            AuthorCombo.ItemsSource = authors;
        }

        private void LoadGenres()
        {
            var genres = _genreService.GetAllGenres();
            GenreCombo.ItemsSource = genres;
        }

        private void SetupUI()
        {
            if (_bookToEdit != null)
            {
                TitleText.Text = "Редактирование книги";
                TitleBox.Text = _bookToEdit.Title;
                AuthorCombo.SelectedItem = _authorService.GetAuthorById(_bookToEdit.AuthorId);
                GenreCombo.SelectedItem = _genreService.GetGenreById(_bookToEdit.GenreId);
                YearBox.Text = _bookToEdit.PublishYear.ToString();
                ISBNBox.Text = _bookToEdit.ISBN;
                QuantityBox.Text = _bookToEdit.QuantityInStock.ToString();
            }
            else
            {
                TitleText.Text = "Добавление новой книги";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput(out var errors))
                {
                    MessageBox.Show($"Ошибки ввода:\n{errors}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var book = _bookToEdit ?? new Book();
                book.Title = TitleBox.Text.Trim();
                book.AuthorId = ((Author)AuthorCombo.SelectedItem).Id;
                book.GenreId = ((Genre)GenreCombo.SelectedItem).Id;
                book.PublishYear = int.Parse(YearBox.Text);
                book.ISBN = ISBNBox.Text.Trim();
                book.QuantityInStock = int.Parse(QuantityBox.Text);

                if (_bookToEdit == null)
                    _bookService.AddBook(book);
                else
                    _bookService.UpdateBook(book);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput(out string errors)
        {
            var errorList = new System.Text.StringBuilder();

            if (string.IsNullOrWhiteSpace(TitleBox.Text))
                errorList.AppendLine("• Название книги не может быть пустым");

            if (AuthorCombo.SelectedItem == null || ((Author)AuthorCombo.SelectedItem).Id == 0)
                errorList.AppendLine("• Выберите автора");

            if (GenreCombo.SelectedItem == null || ((Genre)GenreCombo.SelectedItem).Id == 0)
                errorList.AppendLine("• Выберите жанр");

            if (!int.TryParse(YearBox.Text, out int year) || year <= 0 || year > DateTime.Now.Year)
                errorList.AppendLine($"• Год должен быть от 1 до {DateTime.Now.Year}");

            if (string.IsNullOrWhiteSpace(ISBNBox.Text) || ISBNBox.Text.Length > 13)
                errorList.AppendLine("• ISBN должен содержать до 13 символов");

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
                errorList.AppendLine("• Количество не может быть отрицательным");

            errors = errorList.ToString();
            return string.IsNullOrEmpty(errors);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private bool IsTextAllowed(string text) => System.Text.RegularExpressions.Regex.IsMatch(text, @"^[0-9]+$");
    }
}