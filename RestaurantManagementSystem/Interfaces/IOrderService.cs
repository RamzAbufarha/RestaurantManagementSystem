using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Enums;

namespace RestaurantManagementSystem.Interfaces;

public interface IOrderService
{
    void PlaceOrder(Order order);

    decimal CalculateTotal(Order order);

    Order? GetNextOrder();
    
    void UpdateItemStatus(Order order, OrderItem item, PreparationStatus status);
    
    bool CompleteOrder(Order order);
}