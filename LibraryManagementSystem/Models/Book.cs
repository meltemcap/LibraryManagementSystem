using LibraryManagementSystem.Interfaces;
using System;

namespace LibraryManagementSystem.Models
{
    // Book sınıfı → LibraryItem'dan kalıtım alır (Inheritance)

    public class Book : LibraryItem, IBorrowable
    {
        // Encapsulation → private fields
        private string isbn;

        private bool isBorrowed = false; // Kitap ödünçte mi?
        private DateTime borrowDate;
        public DateTime BorrowDate 
        { 
            get => borrowDate; 
            set => borrowDate = value; 
        }

        public Member BorrowedBy { get; set; }
        public bool IsBorrowed
        {
            get { return isBorrowed; }
        }


        // Property
        public string ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }

        // Constructor
        public Book(int id, string title, string author, string isbn)
            : base(id, title, author)
        {
            ISBN = isbn;
        }

        // Polymorphism → Abstract method override
        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Book ID: {Id}, Title: {Title}, Author: {Author}, ISBN: {ISBN}"
            );
        }

        // Borrow işlemi
        public void BorrowItem()

        {
            if (!isBorrowed)
            {
                isBorrowed = true;
                //Borrow tarihi kaydet
                BorrowDate = DateTime.Now;
                Console.WriteLine($"Book '{Title}' borrowed.");
            }
            else
            {
                throw new Exception("Book is already borrowed.");
            }
        }

        
       

        // Return işlemi
        public void ReturnItem()
        {
            if (isBorrowed)
            {
                isBorrowed = false;
                //BorrowDate sıfırla
                BorrowDate = DateTime.MinValue;
                BorrowedBy = null;
                Console.WriteLine($"Book '{Title}' returned.");
                
            }
            else
            {
                throw new Exception("Book was not borrowed.");
            }
        }

        // Availability kontrolü (Interface gereği)
        public bool IsAvailable()
        {
            return !isBorrowed;
        }
        public string Status
        {
            get
            {
                return IsBorrowed ? "Borrowed" : "Available";
            }
        }

    }
}