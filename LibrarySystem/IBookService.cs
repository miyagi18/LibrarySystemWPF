using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public interface IBookService
    {
        Book GetBookByID(int id);                     
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int id);
        List<Book> GetAllBooks();                     
        List<Book> FilterBooks(int? authorId, int? genreId);
        List<Book> SearchBooks(string searchTerm);    
    }
}