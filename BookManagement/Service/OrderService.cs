using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using System.Collections.Generic;

namespace BookManagement.BAL.Service
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;

        public OrderService(OrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public List<Order> GetAllOrders()
        {
            return _orderRepository.GetAllOrders();
        }

        public List<OrderDetail> GetOrderItemsByOrderId(int orderId)
        {
            return _orderRepository.GetOrderItemsByOrderId(orderId);
        }
        public void UpdateOrder(Order updatedOrder)
        {
            _orderRepository.UpdateOrder(updatedOrder);
        }
        public void CreateOrder(Order newOrder)
        {
            _orderRepository.CreateOrder(newOrder);
        }
    }
 
}