using System;
using System.Collections.Generic;
using RestaurantManagementSystem.Enums;

namespace RestaurantManagementSystem.Models;

public class Order
{
    private static int nextOrderNumber = 1;
    
    private int OrderNumber;
    private Customer Customer;
    private List<OrderItem> FoodItems;
    private DateTime OrderDate;
    private OrderType Type;
    private OrderStatus Status;

    public Order(Customer customer, OrderType orderType)
    {
        OrderNumber = nextOrderNumber++;
        Customer = customer;
        Type = orderType;
        Status = OrderStatus.Pending;
        FoodItems = new List<OrderItem>();
        OrderDate = DateTime.Now;
    }

    public int GetOrderNumber()
    {
        return OrderNumber;
    }

    public Customer GetCustomer()
    {
        return Customer;
    }

    public List<OrderItem> GetFoodItems()
    {
        return FoodItems;
    }

    public DateTime GetOrderDate()
    {
        return OrderDate;
    }

    public OrderType GetOrderType()
    {
        return Type;
    }

    public OrderStatus GetStatus()
    {
        return Status;
    }

    public void SetStatus(OrderStatus status)
    {
        Status = status;
    }
}