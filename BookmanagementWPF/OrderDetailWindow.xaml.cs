using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using System.Windows;

namespace BookmanagementWPF
{
    public partial class OrderDetailWindow : Window
    {
        private readonly OrderService _orderService;
        private readonly Order _order;

        public OrderDetailWindow(Order order)
        {
            InitializeComponent();
            _orderService = new OrderService(new OrderRepository(new BansachContext()));
            _order = order;

            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            lblOrderDate.Text = $"Date: {_order.OrderDate?.ToString("yyyy-MM-dd")}";
            lblUserId.Text = $"User ID: {_order.UserId}";
            lblStatus.Text = $"Status: {_order.Status}";
            lblTotalAmount.Text = $"Total: {_order.TotalAmount:C}";

            dataGridItems.ItemsSource = _orderService.GetOrderItemsByOrderId(_order.OrderId);
        }
    }
}
