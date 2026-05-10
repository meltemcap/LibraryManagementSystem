using System;
using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Database
{
    // Singleton Pattern
    // Bu sınıftan sadece bir tane nesne oluşturulabilir
    public class LibraryDatabase
    {
        // Static instance
        private static LibraryDatabase instance;

        public List<Book> Books { get; set; }
        public List<Member> Members { get; set; }
        // Private constructor → dışarıdan new yapılamaz
        private LibraryDatabase()
        {
            Books = new List<Book>();
            Members = new List<Member>();

            // Test üyeleri ekle
            Members.Add(new Member(1, "Ali Veli", "ali@mail.com"));
            Members.Add(new Member(2, "Ayse Demir", "ayse@mail.com"));
        }

        // Global erişim noktası
        public static LibraryDatabase GetInstance()
        {
            // Eğer instance yoksa oluştur
            if (instance == null)
            {
                instance = new LibraryDatabase();
            }

            return instance;
        }
    }
}