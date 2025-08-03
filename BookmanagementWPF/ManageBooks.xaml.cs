using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using System.Collections.Generic;
using System.Windows;

namespace BookmanagementWPF
{
    public partial class ManageBooks : Window
    {
        private BookService _bookService;
        private User _currentUser;

        public ManageBooks(User currentUser) // Thêm constructor có 1 đối số
        {
            InitializeComponent();
            _currentUser = currentUser;

            var context = new BansachContext();
            _bookService = new BookService(new BookRepository(context));

            LoadData();
            ApplyRoleBasedAccess();
        }

        private void LoadData()
        {
            dgBooks.ItemsSource = _bookService.GetAllBooks();
        }

        private void ApplyRoleBasedAccess()
        {
            bool isAdmin = _currentUser.RoleId == 1;
            btnAdd.IsEnabled = isAdmin;
            btnEdit.IsEnabled = isAdmin;
            btnDelete.IsEnabled = isAdmin;
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var form = new AddEditBookWindow(_bookService);
            if (form.ShowDialog() == true) LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgBooks.SelectedItem as Book;
            if (selected != null)
            {
                var form = new AddEditBookWindow(_bookService, selected);
                if (form.ShowDialog() == true) LoadData();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgBooks.SelectedItem as Book;
            if (selected != null)
            {
                _bookService.DeleteBook(selected.BookId);
                LoadData();
            }
        }
    }
}
