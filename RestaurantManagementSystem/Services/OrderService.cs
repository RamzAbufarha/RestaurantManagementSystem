using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
using System.Collections.Generic;
using RestaurantManagementSystem.Enums;

namespace RestaurantManagementSystem.Services;

public class OrderService : IOrderService
{

    private Queue<Order> dineInOrders;
    private Queue<Order> deliveryOrders;
    
    public OrderService()
    {
        dineInOrders = new Queue<Order>();
        deliveryOrders = new Queue<Order>();
    }
    
    public void PlaceOrder(Order order)
    {
        if (order.GetOrderType() == OrderType.DineIn)
        {
            dineInOrders.Enqueue(order);
        }
        else
        {
            deliveryOrders.Enqueue(order);
        }
        
        Console.WriteLine("Order placed successfully!");
    }

    public Order? GetNextOrder()
    {
        if (dineInOrders.Count > 0)
        {
            return dineInOrders.Dequeue();
        }

        if (deliveryOrders.Count > 0)
        {
            return deliveryOrders.Dequeue();
        }
        return null;
    }
    
    public decimal CalculateTotal(Order order)
    {
        decimal total = 0;

        foreach (OrderItem item in order.GetFoodItems())
        {
            total += item.GetPrice();
        }

        return total;
    }

    public void UpdateItemStatus(Order order, OrderItem item, PreparationStatus status)
    {
        item.SetStatus(status);
        UpdateOrderStatus(order);
    }

    public void UpdateOrderStatus(Order order)
    {
        List<OrderItem> items = order.GetFoodItems();
        
        bool allPending = true;
        bool allReady = true;

        foreach (OrderItem item in items)
        {
            if (item.GetStatus() != PreparationStatus.Pending)
            {
                allPending = false;
            }

            if (item.GetStatus() != PreparationStatus.Ready)
            {
                allReady = false;
            }
        }

        if (allPending)
        {
            order.SetStatus(OrderStatus.Pending);
        }
        else if (allReady)
        {
            order.SetStatus(OrderStatus.Ready);
        }
        else
        {
            order.SetStatus(OrderStatus.Preparing);
        }
    }

    public bool CompleteOrder(Order order)
    {
        if (order.GetStatus() != OrderStatus.Ready)
        {
            return false;
        }
        
        order.SetStatus(OrderStatus.Completed);
        return true;
    }
}