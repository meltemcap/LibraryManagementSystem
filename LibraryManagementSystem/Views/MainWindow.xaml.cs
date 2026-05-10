using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using LibraryManagementSystem.Database;
using LibraryManagementSystem.Factory;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Strategy;

namespace LibraryManagementSystem.Views
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _clock;

        public MainWindow()
        {
            InitializeComponent();

            // Saat güncelleyici
            _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _clock.Tick += (s, e) => lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  |  HH:mm:ss");
            _clock.Start();
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  |  HH:mm:ss");

            // Başlangıç sayfası
            ShowPage(pageDashboard, "Dashboard");
            SetActiveNav(btnNavDashboard);
            UpdateDashboard();
        }

        // ===================== NAVIGATION =====================
        private void ShowPage(UIElement page, string title)
        {
            // Tüm sayfaları gizle
            pageDashboard.Visibility    = Visibility.Collapsed;
            pageAddBook.Visibility      = Visibility.Collapsed;
            pageViewBooks.Visibility    = Visibility.Collapsed;
            pageBorrow.Visibility       = Visibility.Collapsed;
            pageReturn.Visibility       = Visibility.Collapsed;
            pageAddMember.Visibility    = Visibility.Collapsed;
            pageLateFee.Visibility      = Visibility.Collapsed;

            page.Visibility = Visibility.Visible;
            lblPageTitle.Text = title;
        }

        private void SetActiveNav(Button active)
        {
            Button[] navButtons = {
                btnNavDashboard, btnNavAddBook, btnNavViewBooks,
                btnNavBorrow, btnNavReturn, btnNavAddMember, btnNavLateFee
            };
            foreach (var btn in navButtons)
                btn.Style = (Style)FindResource("NavButton");

            active.Style = (Style)FindResource("ActiveNavButton");
        }

        private void btnNavDashboard_Click(object sender, RoutedEventArgs e)
        {
            UpdateDashboard();
            ShowPage(pageDashboard, "Dashboard");
            SetActiveNav(btnNavDashboard);
        }

        private void btnNavAddBook_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(pageAddBook, "Add Book");
            SetActiveNav(btnNavAddBook);
        }

        private void btnNavViewBooks_Click(object sender, RoutedEventArgs e)
        {
            LoadViewBooks();
            ShowPage(pageViewBooks, "View Books");
            SetActiveNav(btnNavViewBooks);
        }

        private void btnNavBorrow_Click(object sender, RoutedEventArgs e)
        {
            LoadBorrowData();
            ShowPage(pageBorrow, "Borrow Book");
            SetActiveNav(btnNavBorrow);
        }

        private void btnNavReturn_Click(object sender, RoutedEventArgs e)
        {
            LoadReturnData();
            ShowPage(pageReturn, "Return Book");
            SetActiveNav(btnNavReturn);
        }

        private void btnNavAddMember_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(pageAddMember, "Add Member");
            SetActiveNav(btnNavAddMember);
        }

        private void btnNavLateFee_Click(object sender, RoutedEventArgs e)
        {
            feeResultCard.Visibility = Visibility.Collapsed;
            ShowPage(pageLateFee, "Late Fee Calculator");
            SetActiveNav(btnNavLateFee);
        }

        // ===================== DASHBOARD =====================
        private void UpdateDashboard()
        {
            var db = LibraryDatabase.GetInstance();
            int total = db.Books.Count;
            int borrowed = db.Books.Count(b => b.IsBorrowed);
            int available = total - borrowed;

            lblTotalBooks.Text = total.ToString();
            lblBorrowedBooks.Text = borrowed.ToString();
            lblAvailableBooks.Text = available.ToString();

            // Dashboard grid'i güncelle
            dgvDashboardBooks.ItemsSource = null;
            dgvDashboardBooks.ItemsSource = db.Books;
        }

        // ===================== ADD BOOK =====================
        private void btnSaveBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtAddBookId.Text, out int id))
                {
                    ShowMessage("⚠️ Book ID must be a valid number.", isError: true);
                    return;
                }
                string title = txtAddBookTitle.Text.Trim();
                string author = txtAddBookAuthor.Text.Trim();
                string isbn = txtAddBookISBN.Text.Trim();

                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author) || string.IsNullOrEmpty(isbn))
                {
                    ShowMessage("⚠️ Please fill in all fields.", isError: true);
                    return;
                }

                var item = LibraryItemFactory.CreateItem(
                    "Book",
                    id, 
                    title,
                    author,
                    isbn);

                var db = LibraryDatabase.GetInstance();

                db.Books.Add((Book)item);

                ShowMessage("✅ Book added successfully!");

                txtAddBookId.Clear();
                txtAddBookTitle.Clear();
                txtAddBookAuthor.Clear();
                txtAddBookISBN.Clear();
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, isError: true);
            }
        }

        // ===================== VIEW BOOKS =====================
        private void LoadViewBooks(string filter = "")
        {
            var db = LibraryDatabase.GetInstance();
            var books = string.IsNullOrEmpty(filter)
                ? db.Books
                : db.Books.Where(b => b.Title.ToLower().Contains(filter.ToLower())).ToList();

            dgvViewBooks.ItemsSource = null;
            dgvViewBooks.ItemsSource = books;
        }

        private void txtViewSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            searchPlaceholder.Visibility = string.IsNullOrEmpty(txtViewSearch.Text)
                ? Visibility.Visible : Visibility.Collapsed;
            LoadViewBooks(txtViewSearch.Text);
        }

        private void btnRefreshBooks_Click(object sender, RoutedEventArgs e)
        {
            txtViewSearch.Clear();
            LoadViewBooks();
        }

        // ===================== BORROW =====================
        private void LoadBorrowData()
        {
            var db = LibraryDatabase.GetInstance();

            cmbBorrowBook.DisplayMemberPath = "Title";
            cmbBorrowBook.SelectedValuePath = "Id";
            cmbBorrowBook.ItemsSource = null;
            cmbBorrowBook.ItemsSource = db.Books.Where(b => !b.IsBorrowed).ToList();

            cmbBorrowMember.DisplayMemberPath = "Name";
            cmbBorrowMember.SelectedValuePath = "MemberId";
            cmbBorrowMember.ItemsSource = null;
            cmbBorrowMember.ItemsSource = db.Members;
        }

        private void btnBorrow_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbBorrowBook.SelectedValue == null)
                {
                    ShowMessage("⚠️ Please select a book.", isError: true);
                    return;
                }
                if (cmbBorrowMember.SelectedValue == null)
                {
                    ShowMessage("⚠️ Please select a member.", isError: true);
                    return;
                }

                var db = LibraryDatabase.GetInstance();
                int bookId = cmbBorrowBook.SelectedValue != null ? Convert.ToInt32(cmbBorrowBook.SelectedValue) : 0;
                int memberId = cmbBorrowMember.SelectedValue != null ? Convert.ToInt32(cmbBorrowMember.SelectedValue) : 0;

                var book = db.Books.FirstOrDefault(b => b.Id == bookId);
                var member = db.Members.FirstOrDefault(m => m.MemberId == memberId);

                if (book == null) { ShowMessage("❌ Book not found.", isError: true); return; }
                if (member == null) { ShowMessage("❌ Member not found.", isError: true); return; }

                book.BorrowedBy = member;
                book.BorrowItem();

                ShowMessage($"✅ '{book.Title}' borrowed by {member.Name}!");
                LoadBorrowData();
            }
            catch (Exception ex)
            {
                ShowMessage("❌ " + ex.Message, isError: true);
            }
        }

        // ===================== RETURN =====================
        private void LoadReturnData()
        {
            var db = LibraryDatabase.GetInstance();
            cmbReturnBook.DisplayMemberPath = "Title";
            cmbReturnBook.SelectedValuePath = "Id";
            cmbReturnBook.ItemsSource = null;
            cmbReturnBook.ItemsSource = db.Books.Where(b => b.IsBorrowed).ToList();
            lblReturnBorrowedBy.Text = "Borrowed By: —";
        }

        private void cmbReturnBook_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbReturnBook.SelectedItem is Book book)
            {
                lblReturnBorrowedBy.Text = book.BorrowedBy != null
                    ? "Borrowed By: " + book.BorrowedBy.Name
                    : "Borrowed By: —";
            }
        }

        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbReturnBook.SelectedValue == null)
                {
                    ShowMessage("⚠️ Please select a book.", isError: true);
                    return;
                }

                var db = LibraryDatabase.GetInstance();
                int bookId = cmbReturnBook.SelectedValue != null ? Convert.ToInt32(cmbReturnBook.SelectedValue) : 0;
                var book = db.Books.FirstOrDefault(b => b.Id == bookId);

                if (book == null) { ShowMessage("❌ Book not found.", isError: true); return; }

                book.ReturnItem();
                ShowMessage("✅ Book returned successfully!");
                LoadReturnData();
            }
            catch (Exception ex)
            {
                ShowMessage("❌ " + ex.Message, isError: true);
            }
        }

        // ===================== ADD MEMBER =====================
        private void btnAddMember_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMemberName.Text) || string.IsNullOrWhiteSpace(txtMemberEmail.Text))
                {
                    ShowMessage("⚠️ Please fill in all fields.", isError: true);
                    return;
                }

                var db = LibraryDatabase.GetInstance();
                int newId = db.Members.Count + 1;
                var member = new Member(newId, txtMemberName.Text.Trim(), txtMemberEmail.Text.Trim());
                db.Members.Add(member);

                ShowMessage("✅ Member added successfully!");
                txtMemberName.Clear();
                txtMemberEmail.Clear();
            }
            catch (Exception ex)
            {
                ShowMessage("❌ " + ex.Message, isError: true);
            }
        }

        // ===================== LATE FEE =====================
        private void btnCalculateFee_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDaysLate.Text, out int daysLate))
                {
                    ShowMessage("⚠️ Please enter a valid number of days.", isError: true);
                    return;
                }

                if (cmbFeeItemType.SelectedItem == null)
                {
                    ShowMessage("⚠️ Please select an item type.", isError: true);
                    return;
                }

                string itemType = (cmbFeeItemType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

                LateFeeContext context = itemType == "Book"
                    ? new LateFeeContext(new BookLateFeeStrategy())
                    : new LateFeeContext(new MagazineLateFeeStrategy());

                double fee = context.ExecuteStrategy(daysLate);

                lblFeeResult.Text = fee.ToString("F2") + " TL";
                feeResultCard.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ShowMessage("❌ " + ex.Message, isError: true);
            }
        }

        // ===================== HELPER =====================
        private void ShowMessage(string msg, bool isError = false)
        {
            MessageBox.Show(msg, isError ? "Error" : "Success",
                MessageBoxButton.OK,
                isError ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }
    }
}
