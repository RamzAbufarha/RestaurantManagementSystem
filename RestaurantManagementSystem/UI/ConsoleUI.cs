
using System;
using RestaurantManagementSystem.Enums;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.UI;

public class ConsoleUI
{
    private IMenuService menuService;
    private IOrderService orderService;

    public ConsoleUI(IMenuService menuService, IOrderService orderService)
    {
        this.menuService = menuService;
        this.orderService = orderService;
    }

    public void ShowMainMenu()
    {
        int choice = 0;

        while (choice != 4)
        {
            Console.WriteLine("\n ABUFARHA RESTAURANT ");
            Console.WriteLine("1. View Menu");
            Console.WriteLine("2. Place Order");
            Console.WriteLine("3. Process Next Order");
            Console.WriteLine("4. Exit");
            Console.Write("Choose: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                menuService.DisplayMenu();
            }
            else if (choice == 2)
            {
                PlaceOrder();
            }
            else if (choice == 3)
            {
                ProcessNextOrder();
            }
            else if (choice == 4)
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
    }

    private void PlaceOrder()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your phone: ");
        string phone = Console.ReadLine();

        Console.WriteLine("\nSelect Order Type:");
        Console.WriteLine("1. Dine-In");
        Console.WriteLine("2. Delivery");
        Console.Write("Choose: ");

        int typeChoice = int.Parse(Console.ReadLine());

        OrderType orderType;

        if (typeChoice == 1)
        {
            orderType = OrderType.DineIn;
        }
        else if (typeChoice == 2)
        {
            orderType = OrderType.Delivery;
        }
        else
        {
            Console.WriteLine("Invalid order type!");
            return;
        }

        Customer customer = new Customer(name, phone);
        Order order = new Order(customer, orderType);

        menuService.DisplayMenu();

        Console.Write("Enter Item Name: ");
        string itemName = Console.ReadLine();

        Item item = menuService.GetFoodItemByName(itemName);

        if (item == null)
        {
            Console.WriteLine("Item not found!");
            return;
        }

        Console.Write("Enter Quantity: ");
        int quantity = int.Parse(Console.ReadLine());

        if (quantity <= 0)
        {
            Console.WriteLine("Invalid quantity!");
            return;
        }

        OrderItem orderItem = new OrderItem(item, quantity);
        order.GetFoodItems().Add(orderItem);

        orderService.PlaceOrder(order);

        Console.WriteLine("\n===== RECEIPT =====");
        Console.WriteLine("Order Number: " + order.GetOrderNumber());
        Console.WriteLine("Customer: " + order.GetCustomer().GetName());
        Console.WriteLine("Order Type: " + order.GetOrderType());
        Console.WriteLine("Date: " + order.GetOrderDate());
        Console.WriteLine(item.GetDetails());
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Total: " + orderService.CalculateTotal(order));
        Console.WriteLine("Order Status: " + order.GetStatus());
    }

    private void ProcessNextOrder()
    {
        Order order = orderService.GetNextOrder();

        if (order == null)
        {
            Console.WriteLine("There are no pending orders!");
            return;
        }

        Console.WriteLine("\n===== PROCESSING ORDER =====");
        Console.WriteLine("Order Number: " + order.GetOrderNumber());
        Console.WriteLine("Customer: " + order.GetCustomer().GetName());
        Console.WriteLine("Order Type: " + order.GetOrderType());

        foreach (OrderItem item in order.GetFoodItems())
        {
            Console.WriteLine("\nItem: " + item.GetItem().getName());
            Console.WriteLine("Quantity: " + item.GetQuantity());

            item.SetStatus(PreparationStatus.Preparing);
            orderService.UpdateItemStatus(
                order, item, PreparationStatus.Preparing);

            Console.WriteLine("Status: Preparing");

            Console.Write("Is this item ready? (Y/N): ");
            string answer = Console.ReadLine();

            if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                orderService.UpdateItemStatus(
                    order, item, PreparationStatus.Ready);

                Console.WriteLine("Item is Ready!");
            }
            else
            {
                Console.WriteLine("Item is still Preparing.");
            }
        }

        Console.WriteLine("\nOrder Status: " + order.GetStatus());

        if (order.GetStatus() == OrderStatus.Ready)
        {
            Console.Write("Has the order been delivered? (Y/N): ");
            string answer = Console.ReadLine();

            if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                if (orderService.CompleteOrder(order))
                {
                    Console.WriteLine("Order completed successfully!");
                }
            }
        }
        else
        {
            Console.WriteLine("Order is not ready for delivery yet.");
        }
    }
}
