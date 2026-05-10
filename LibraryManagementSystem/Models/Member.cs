using System;

namespace LibraryManagementSystem.Models
{
    // Member sınıfı → kütüphane üyesini temsil eder
    public class Member
    {
        // Encapsulation → private fields
        private int memberId;
        private string name;
        private string email;

        // Property'ler → kontrollü erişim sağlar
        public int MemberId
        {
            get { return memberId; }
            set { memberId = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        // Constructor
        public Member(int memberId, string name, string email)
        {
            MemberId = memberId;
            Name = name;
            Email = email;
        }

        // Üye bilgilerini gösteren metod
        public void DisplayMember()
        {
            Console.WriteLine(
                $"Member ID: {MemberId}, Name: {Name}, Email: {Email}"
            );
        }
    }
}