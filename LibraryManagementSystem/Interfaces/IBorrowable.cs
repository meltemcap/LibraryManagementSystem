using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Interfaces
{
    internal interface IBorrowable
    {
        // Kitap ödünç alma
        void BorrowItem();

        // Kitap iade etme
        void ReturnItem();
        bool IsAvailable();
    }
}
