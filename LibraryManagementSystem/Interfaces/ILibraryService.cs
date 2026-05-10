using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    // Interface → soyut davranış tanımlar
    // Library işlemlerinin nasıl yapılacağını belirler
    public interface ILibraryService
    {
        // Kitap ekleme
        void AddBook(Book book);

        // Kitapları listeleme
        List<Book> GetAllBooks();

        // Kitap silme
        void RemoveBook(int bookId);

        // Kitap arama
        Book FindBookById(int bookId);
    }
}
