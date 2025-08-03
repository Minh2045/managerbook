using Bookmanagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Bookmanagement.DAL.Repository
{
    public class OrderRepository
    {
        private readonly BansachContext _context;

        public OrderRepository(BansachContext context)
        {
            _context = context;
        }
        public void UpdateOrder(Order updatedOrder)
        {
            var existingOrder = _context.Orders.Find(updatedOrder.OrderId);
            if (existingOrder != null)
            {
                existingOrder.Status = updatedOrder.Status;
                existingOrder.TotalAmount = updatedOrder.TotalAmount;
                existingOrder.OrderDate = updatedOrder.OrderDate;
                existingOrder.UserId = updatedOrder.UserId;
                _context.SaveChanges();
            }
        }
        public List<Order> GetAllOrders()
        {
            var orders = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Book)
                .ToList();
            Console.WriteLine($"Retrieved {orders.Count} orders from database.");
            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, User: {order.User?.FullName ?? "N/A"}, Status: {order.Status}");
            }
            return orders;
        }

        public List<OrderDetail> GetOrderItemsByOrderId(int orderId)
        {
            return _context.OrderDetails
                .Include(od => od.Book)
                .Where(od => od.OrderId == orderId)
                .ToList();
        }
        public void CreateOrder(Order newOrder)
        {
            _context.Orders.Add(newOrder);
            _context.SaveChanges();
        }
    }
}