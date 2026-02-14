using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    public interface IGenreService
    {
        Genre GetGenreById(int id);
        void AddGenre(Genre genre);
        void UpdateGenre(Genre genre);
        void DeleteGenre(int id);
        List<Genre> GetAllGenres();
    }

    public class GenreService : IGenreService
    {
        private readonly LibraryContext _context;

        public GenreService(LibraryContext context) => _context = context;

        public Genre GetGenreById(int id) => _context.Genres.Find(id);

        public void AddGenre(Genre genre)
        {
            ValidateGenre(genre);
            _context.Genres.Add(genre);
            _context.SaveChanges();
        }

        public void UpdateGenre(Genre genre)
        {
            ValidateGenre(genre);
            _context.Genres.Update(genre);
            _context.SaveChanges();
        }

        public void DeleteGenre(int id)
        {
            var genre = _context.Genres.Find(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                _context.SaveChanges();
            }
        }

        public List<Genre> GetAllGenres() => _context.Genres.ToList();

        private void ValidateGenre(Genre genre)
        {
            if (genre == null)
                throw new ArgumentNullException(nameof(genre));

            if (string.IsNullOrWhiteSpace(genre.Name))
                throw new ArgumentException("Название жанра не может быть пустым");
        }
    }
}