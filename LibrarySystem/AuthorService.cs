using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    public interface IAuthorService
    {
        Author GetAuthorById(int id);
        void AddAuthor(Author author);
        void UpdateAuthor(Author author);
        void DeleteAuthor(int id);
        List<Author> GetAllAuthors();
    }

    public class AuthorService : IAuthorService
    {
        private readonly LibraryContext _context;

        public AuthorService(LibraryContext context) => _context = context;

        public Author GetAuthorById(int id) => _context.Authors.Find(id);

        public void AddAuthor(Author author)
        {
            ValidateAuthor(author);
            _context.Authors.Add(author);
            _context.SaveChanges();
        }

        public void UpdateAuthor(Author author)
        {
            ValidateAuthor(author);
            _context.Authors.Update(author);
            _context.SaveChanges();
        }

        public void DeleteAuthor(int id)
        {
            var author = _context.Authors.Find(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                _context.SaveChanges();
            }
        }

        public List<Author> GetAllAuthors() => _context.Authors.ToList();

        private void ValidateAuthor(Author author)
        {
            if (author == null)
                throw new ArgumentNullException(nameof(author));

            if (string.IsNullOrWhiteSpace(author.FirstName))
                throw new ArgumentException("Имя автора не может быть пустым");

            if (string.IsNullOrWhiteSpace(author.LastName))
                throw new ArgumentException("Фамилия автора не может быть пустой");

            if (author.BirthDate > DateTime.Now)
                throw new ArgumentException("Дата рождения не может быть в будущем");

            if (string.IsNullOrWhiteSpace(author.Country))
                throw new ArgumentException("Страна не может быть пустой");
        }
    }
}