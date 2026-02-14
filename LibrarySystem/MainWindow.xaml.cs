using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LibrarySystem
{
    public partial class MainWindow : Window
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly IGenreService _genreService;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                var context = new LibraryContext();
                _bookService = new BookService(context);
                _authorService = new AuthorService(context);
                _genreService = new GenreService(context);

                LoadFilters();
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Критическая ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void LoadFilters()
        {
            try
            {
                // Загружаем авторов и добавляем пункт "Все авторы"
                var authors = _authorService.GetAllAuthors();
                var authorList = new List<Author> { new Author { Id = 0, FirstName = "Все", LastName = "авторы" } };
                authorList.AddRange(authors);
                AuthorFilter.ItemsSource = authorList;
                AuthorFilter.SelectedIndex = 0;

                // Загружаем жанры и добавляем пункт "Все жанры"
                var genres = _genreService.GetAllGenres();
                var genreList = new List<Genre> { new Genre { Id = 0, Name = "Все жанры" } };
                genreList.AddRange(genres);
                GenreFilter.ItemsSource = genreList;
                GenreFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadBooks()
        {
            try
            {
                BooksGrid.ItemsSource = _bookService.GetAllBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки книг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            try
            {
                var author = AuthorFilter.SelectedItem as Author;
                var genre = GenreFilter.SelectedItem as Genre;
                var searchTerm = SearchBox.Text;

                var books = _bookService.GetAllBooks();

                // Фильтр по автору
                if (author != null && author.Id != 0)
                    books = books.Where(b => b.AuthorId == author.Id).ToList();

                // Фильтр по жанру
                if (genre != null && genre.Id != 0)
                    books = books.Where(b => b.GenreId == genre.Id).ToList();

                // Поиск по названию
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    books = books.Where(b => b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                BooksGrid.ItemsSource = books;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтра: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilter();
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new BookEditorWindow(_bookService, _authorService, _genreService);
                if (window.ShowDialog() == true)
                {
                    LoadBooks();
                    LoadFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BooksGrid.SelectedItem is Book selectedBook)
                {
                    var window = new BookEditorWindow(_bookService, _authorService, _genreService, selectedBook);
                    if (window.ShowDialog() == true)
                    {
                        LoadBooks();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите книгу для редактирования", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BooksGrid.SelectedItem is Book selectedBook)
                {
                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить книгу '{selectedBook.Title}'?",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        _bookService.DeleteBook(selectedBook.Id);
                        LoadBooks();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите книгу для удаления", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new AuthorManagementWindow(_authorService);
                window.ShowDialog();
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new GenreManagementWindow(_genreService);
                window.ShowDialog();
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}