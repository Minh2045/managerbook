using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace BookmanagementWPF
{
    public partial class ManageOrders : Window
    {
        private readonly OrderService _orderService;
        private List<Order> _orders = new();

        public ManageOrders(BansachContext context)
        {
            InitializeComponent();
            _orderService = new OrderService(new OrderRepository(context));
            LoadOrders();
            if (cbStatusFilter != null)
            {
                cbStatusFilter.SelectedIndex = 0; // Chọn "All"
            }
        }

        private void LoadOrders()
        {
            _orders = _orderService.GetAllOrders();
            if (_orders == null || !_orders.Any())
            {
                MessageBox.Show("No orders found in database!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (dataGridOrders != null)
            {
                dataGridOrders.ItemsSource = _orders;
                dataGridOrders.Items.Refresh(); // Làm mới giao diện
                Console.WriteLine($"Loaded {_orders.Count} orders into DataGrid.");
            }
            else
            {
                MessageBox.Show("dataGridOrders is null!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterOrdersByStatus();
        }

        private void FilterOrdersByStatus()
        {
            var selectedStatus = (cbStatusFilter.SelectedItem as ComboBoxItem)?.Content as string;
            if (dataGridOrders == null) return;

            if (string.IsNullOrEmpty(selectedStatus) || selectedStatus == "All")
            {
                dataGridOrders.ItemsSource = _orders;
            }
            else
            {
                dataGridOrders.ItemsSource = _orders.Where(o => o.Status == selectedStatus).ToList();
            }
            dataGridOrders.Items.Refresh(); // Làm mới giao diện
            Console.WriteLine($"Filtered {dataGridOrders.Items.Count} orders with status: {selectedStatus ?? "All"}");
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int orderId)
            {
                var selectedOrder = _orders.Find(o => o.OrderId == orderId);
                if (selectedOrder != null)
                {
                    ShowOrderDetails(selectedOrder);
                }
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int orderId)
            {
                var selectedOrder = _orders.Find(o => o.OrderId == orderId);
                if (selectedOrder != null)
                {
                    var result = MessageBox.Show("Mark this order as Completed?", "Update Status", MessageBoxButton.YesNo);
                    if (result == MessageBoxResult.Yes)
                    {
                        selectedOrder.Status = "Completed";
                        _orderService.UpdateOrder(selectedOrder);
                        MessageBox.Show("Order status updated.");
                        LoadOrders(); // Tải lại danh sách
                        FilterOrdersByStatus(); // Áp lại bộ lọc
                    }
                }
            }
        }
        private void Statistic_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtMonth.Text, out int month) && int.TryParse(txtYear.Text, out int year))
            {
                int count = _orders.Count(o =>
                    o.OrderDate.HasValue &&
                    o.OrderDate.Value.Month == month &&
                    o.OrderDate.Value.Year == year);

                MessageBox.Show($"Số lượng đơn hàng trong tháng {month}/{year}: {count}", "Thống kê đơn hàng");
            }
            else
            {
                MessageBox.Show("Vui lòng nhập tháng và năm hợp lệ!", "Lỗi nhập liệu");
            }
        }

        private void ShowOrderDetails(Order selectedOrder)
        {
            var detailWindow = new OrderDetailWindow(selectedOrder);
            detailWindow.ShowDialog();
        }
    }
}
