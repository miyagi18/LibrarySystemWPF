using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Book GetBookByID(int id)
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .FirstOrDefault(b => b.Id == id);
        }

        public void AddBook(Book book)
        {
            ValidateBook(book);
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBook(Book book)
        {
            ValidateBook(book);
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

        public List<Book> GetAllBooks()
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .ToList();
        }

        public List<Book> FilterBooks(int? authorId, int? genreId)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (authorId.HasValue && authorId.Value > 0)
                query = query.Where(b => b.AuthorId == authorId.Value);

            if (genreId.HasValue && genreId.Value > 0)
                query = query.Where(b => b.GenreId == genreId.Value);

            return query.ToList();
        }

        public List<Book> SearchBooks(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllBooks();

            // Используем EF.Functions.Like для регистронезависимого поиска (зависит от коллации БД)
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Where(b => EF.Functions.Like(b.Title, $"%{searchTerm}%"))
                .ToList();
        }

        private void ValidateBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Название книги не может быть пустым", nameof(book.Title));

            if (book.PublishYear <= 0 || book.PublishYear > DateTime.Now.Year)
                throw new ArgumentException($"Год издания должен быть в диапазоне 1-{DateTime.Now.Year}", nameof(book.PublishYear));

            if (book.QuantityInStock < 0)
                throw new ArgumentException("Количество книг в наличии не может быть отрицательным", nameof(book.QuantityInStock));

            if (string.IsNullOrWhiteSpace(book.ISBN) || book.ISBN.Length > 13)
                throw new ArgumentException("ISBN должен содержать до 13 символов", nameof(book.ISBN));
        }
    }
}