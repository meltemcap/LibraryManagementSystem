using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Factory
{
    // Factory Pattern
    // Nesne oluşturma işlemini merkezi hale getirir
    public class LibraryItemFactory
    {
        public static LibraryItem CreateItem(
            string itemType,
            int id,
            string title,
            string author,
            string isbn)
        {
            // Hangi tür istenirse ona göre nesne üret
            if (itemType == "Book")
            {
                return new Book(id, title, author, isbn);
            }

            throw new Exception("Geçersiz itemType");
        }
    }
}