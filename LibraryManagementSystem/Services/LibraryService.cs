using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Strategy;

namespace LibraryManagementSystem.Services
{
    // Interface Implementation
    // ILibraryService interface'ini uyguluyoruz

    public class LibraryService : ILibraryService
    {
        // Singleton Pattern
        private static LibraryService instance;

        public static LibraryService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LibraryService();
                }

                return instance;
            }
        }

        // Encapsulation → private liste
        private List<Book> books;

        // Constructor → private yapıldı
        private LibraryService()
        {
            books = new List<Book>();
        }

        // Kitap ekleme
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        // Tüm kitapları getirme
        public List<Book> GetAllBooks()
        {
            return books;
        }

        // Kitap silme
        public void RemoveBook(int bookId)
        {
            var book = books.FirstOrDefault(b => b.Id == bookId);

            if (book != null)
            {
                books.Remove(book);
            }
        }

        // ID ile kitap arama
        public Book FindBookById(int bookId)
        {
            return books.FirstOrDefault(b => b.Id == bookId);
        }
        // Strategy Pattern kullanımı → gecikme cezası hesaplama
        public double CalculateLateFee(int lateDays)
        {
            LateFeeContext context;

            // Book için strategy seç
            context = new LateFeeContext(new BookLateFeeStrategy());

            return context.ExecuteStrategy(lateDays);
        }
    }
}