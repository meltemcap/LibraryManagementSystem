using System;

namespace LibraryManagementSystem.Models
{
    // Abstract class → Abstraction örneği
    // Tüm kütüphane materyalleri bu sınıftan türeyecek

    public abstract class LibraryItem
    {
        // Encapsulation → private fields
        private int id;
        private string title;
        private string author;



        // Property'ler → kontrollü erişim sağlar
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        // Constructor
        public LibraryItem(int id, string title, string author)
        {
            Id = id;
            Title = title;
            Author = author;
        }

        // Abstract method → Polymorphism için kullanılacak
        public abstract void DisplayInfo();
    }
}