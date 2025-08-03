using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
namespace BookmanagementWPF
{
    // cần thêm

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private User _currentUser;
        private BookService _bookService;
        private List<Book> _allBooks = new();
        private OrderService _orderService;
        private int _currentUserId;

        private int _currentUserRoleId;
        public int CurrentUserRoleId
        {
            get => _currentUserRoleId;
            set
            {
                if (_currentUserRoleId != value)
                {
                    _currentUserRoleId = value;
                    OnPropertyChanged(nameof(CurrentUserRoleId));
                }
            }
        }
        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            CurrentUserRoleId = _currentUser.RoleId;
            _bookService = new BookService(new BookRepository(new BansachContext()));
            _orderService = new OrderService(new OrderRepository(new BansachContext()));
            this.DataContext = this;

            LoadCategories();
            LoadBooks();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void LoadCategories()
        {
            var categories = _bookService.GetCategories();

            // Tạo danh sách mới có "All Categories"
            var allWithDefault = new List<Category>
    {
        new Category { CategoryId = 0, CategoryName = "All Categories" }
    };
            allWithDefault.AddRange(categories);

            cbCategoryFilter.ItemsSource = allWithDefault;
            cbCategoryFilter.SelectedIndex = 0;
        }

        private void LoadBooks()
        {
            _allBooks = _bookService.GetAllBooks();
            bookItems.ItemsSource = _allBooks;
        }

        private void FilterBooks()
        {
            if (_allBooks == null) return;

            string keyword = txtSearch.Text.Trim().ToLower();
            int selectedCategoryId = cbCategoryFilter.SelectedValue is int id ? id : 0;

            var filtered = _allBooks.Where(b =>
                (string.IsNullOrEmpty(keyword) || b.Title?.ToLower().Contains(keyword) == true) &&
                (selectedCategoryId == 0 || b.CategoryId == selectedCategoryId)).ToList();

            bookItems.ItemsSource = filtered;
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            FilterBooks();
        }

        private void cbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterBooks();
        }

        private void ManageBooks_Click(object sender, RoutedEventArgs e)
        {
            var bookWindow = new ManageBooks(_currentUser);
            bookWindow.ShowDialog();
            LoadBooks(); // reload lại toàn bộ
            FilterBooks(); // áp lại bộ lọc nếu có
        }

        private void ManageUsers_Click(object sender, RoutedEventArgs e)
        {
            var userWindow = new ManageUsers(_currentUser);
            userWindow.ShowDialog();
        }
        private void ManageOrders_Click(object sender, RoutedEventArgs e)
        {
            var manageOrdersWindow = new ManageOrders(_bookService.GetContext());
            manageOrdersWindow.ShowDialog();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Book book)
            {
                // Kiểm tra vai trò người dùng
                if (CurrentUserRoleId != 2)
                {
                    MessageBox.Show("Only users with Role ID 2 can place orders.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tìm TextBox
                var txtQuantity = GetTextBoxFromButton(btn);
                if (txtQuantity == null)
                {
                    MessageBox.Show("TextBox txtQuantity not found!", "Debug Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Kiểm tra giá trị nhập vào
                if (string.IsNullOrWhiteSpace(txtQuantity.Text))
                {
                    MessageBox.Show("Quantity cannot be empty.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid positive number for quantity.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra tồn kho
                if (book.QuantityInStock == 0)
                {
                    MessageBox.Show($"{book.Title} is out of stock!", "Out of Stock", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (quantity > book.QuantityInStock)
                {
                    MessageBox.Show($"Only {book.QuantityInStock} copies of {book.Title} available!", "Insufficient Stock", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    // Tạo đơn hàng mới
                    var newOrder = new Order
                    {
                        UserId = _currentUser.UserId,
                        OrderDate = DateTime.Now,
                        Status = "Pending",
                        TotalAmount = book.Price * quantity
                    };

                    // Tạo chi tiết đơn hàng
                    var orderDetail = new OrderDetail
                    {
                        BookId = book.BookId,
                        Quantity = quantity,
                        Price = book.Price * quantity
                    };

                    newOrder.OrderDetails.Add(orderDetail);

                    // Cập nhật tồn kho và số lượng đã bán
                    book.QuantityInStock -= quantity;
                    book.QuantitySold += quantity;

                    // Lưu vào cơ sở dữ liệu
                    _orderService.CreateOrder(newOrder);
                    _bookService.UpdateBook(book);

                    MessageBox.Show($"Successfully ordered {quantity} copies of {book.Title}!", "Order Placed", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Làm mới danh sách sách
                    LoadBooks();
                    FilterBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error placing order: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Favorites_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Navigate to favorites.");
        }
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show(); // Mở lại màn hình đăng nhập

            this.Close(); // Đóng MainWindow
        }
        public static T FindAncestor<T>(DependencyObject dependencyObject) where T : DependencyObject
        {
            var parent = VisualTreeHelper.GetParent(dependencyObject);
            if (parent == null) return null;
            if (parent is T) return parent as T;
            return FindAncestor<T>(parent);
        }

        // Hàm tìm TextBox từ Button trong DataTemplate
        private TextBox GetTextBoxFromButton(Button button)
        {
            // Tìm ContentPresenter chứa DataTemplate
            var contentPresenter = FindAncestor<ContentPresenter>(button);
            if (contentPresenter == null)
            {
                MessageBox.Show("ContentPresenter not found!", "Debug Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            // Áp dụng template để đảm bảo các phần tử con được tạo
            contentPresenter.ApplyTemplate();

            // Duyệt qua cây giao diện để tìm TextBox
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(contentPresenter); i++)
            {
                var child = VisualTreeHelper.GetChild(contentPresenter, i);
                if (child is StackPanel stackPanel)
                {
                    return stackPanel.Children.OfType<TextBox>().FirstOrDefault(t => t.Name == "txtQuantity");
                }
                // Nếu StackPanel không trực tiếp là con, tiếp tục tìm sâu hơn
                var textBox = FindTextBoxInVisualTree(child, "txtQuantity");
                if (textBox != null) return textBox;
            }
            return null;
        }

        // Hàm tìm TextBox trong cây giao diện
        private TextBox FindTextBoxInVisualTree(DependencyObject parent, string name)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is TextBox textBox && textBox.Name == name)
                    return textBox;
                var result = FindTextBoxInVisualTree(child, name);
                if (result != null) return result;
            }
            return null;
        }
    }
}
