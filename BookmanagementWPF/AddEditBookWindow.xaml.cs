using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using System;
using System.Windows;

namespace BookmanagementWPF
{
    public partial class AddEditBookWindow : Window
    {
        private readonly BookService _bookService;
        private readonly bool _isEdit;
        private readonly Book _book;

        public AddEditBookWindow(BookService bookService, Book? book = null)
        {
            InitializeComponent();
            _bookService = bookService;
            _isEdit = book != null;
            _book = book ?? new Book();
            LoadCategories();
            if (_isEdit) LoadBookData();
        }

        private void LoadCategories()
        {
            cbCategory.ItemsSource = _bookService.GetCategories();
        }

        private void LoadBookData()
        {
            txtTitle.Text = _book.Title;
            cbCategory.SelectedValue = _book.CategoryId;
            txtPrice.Text = _book.Price.ToString();
            txtStock.Text = _book.QuantityInStock?.ToString();
            txtDescription.Text = _book.Description;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtStock.Text, out int stock) ||
                cbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please enter valid data.");
                return;
            }

            _book.Title = txtTitle.Text.Trim();
            _book.CategoryId = (int)cbCategory.SelectedValue;
            _book.Price = price;
            _book.QuantityInStock = stock;
            _book.Description = txtDescription.Text.Trim();

            if (_isEdit)
                _bookService.UpdateBook(_book);
            else
                _bookService.AddBook(_book);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}