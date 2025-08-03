using Xunit;
using Moq;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using Bookmanagement.DAL.Models;
using System.Collections.Generic;

public class OrderServiceTests
{
    [Fact]
    public void GetAllOrders_ReturnsOrders()
    {
        var mockRepo = new Mock<OrderRepository>(new object[] { null });
        var expectedOrders = new List<Order>
        {
            new Order { OrderId = 1, Status = "Pending" },
            new Order { OrderId = 2, Status = "Completed" }
        };
        mockRepo.Setup(r => r.GetAllOrders()).Returns(expectedOrders);

        var service = new OrderService(mockRepo.Object);

        var result = service.GetAllOrders();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, o => o.Status == "Pending");
        Assert.Contains(result, o => o.Status == "Completed");
    }
}
