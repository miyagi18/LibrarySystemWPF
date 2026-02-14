using System;
using System.Windows;
using System.Windows.Controls;

namespace LibrarySystem
{
    public partial class AuthorEditorWindow : Window
    {
        private readonly IAuthorService _authorService;
        private readonly Author _authorToEdit;

        public AuthorEditorWindow(IAuthorService authorService, Author author = null)
        {
            InitializeComponent();
            _authorService = authorService ?? throw new ArgumentNullException(nameof(authorService));
            _authorToEdit = author;
            SetupUI();
        }

        private void SetupUI()
        {
            if (_authorToEdit != null)
            {
                Title = "Редактирование автора";
                TitleText.Text = $"Редактирование: {_authorToEdit.FullName}";
                LastNameBox.Text = _authorToEdit.LastName.Trim();
                FirstNameBox.Text = _authorToEdit.FirstName.Trim();
                BirthDatePicker.SelectedDate = _authorToEdit.BirthDate;
                CountryBox.Text = _authorToEdit.Country.Trim();
            }
            else
            {
                Title = "Добавление автора";
                TitleText.Text = "Добавление нового автора";
                BirthDatePicker.SelectedDate = DateTime.Now.AddYears(-35);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text))
            {
                MessageBox.Show("Фамилия не может быть пустой", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                LastNameBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(FirstNameBox.Text))
            {
                MessageBox.Show("Имя не может быть пустым", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FirstNameBox.Focus();
                return;
            }

            if (BirthDatePicker.SelectedDate == null || BirthDatePicker.SelectedDate > DateTime.Now)
            {
                MessageBox.Show("Укажите корректную дату рождения (не позже сегодняшнего дня)",
                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                BirthDatePicker.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(CountryBox.Text))
            {
                MessageBox.Show("Страна не может быть пустой", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                CountryBox.Focus();
                return;
            }

            try
            {
                var author = _authorToEdit ?? new Author();
                author.LastName = LastNameBox.Text.Trim();
                author.FirstName = FirstNameBox.Text.Trim();
                author.BirthDate = BirthDatePicker.SelectedDate.Value;
                author.Country = CountryBox.Text.Trim();

                if (_authorToEdit == null)
                {
                    _authorService.AddAuthor(author);
                    MessageBox.Show($"Автор '{author.FullName}' успешно добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _authorService.UpdateAuthor(author);
                    MessageBox.Show($"Данные автора '{author.FullName}' успешно обновлены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения автора: {ex.Message}", "Ошибка",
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