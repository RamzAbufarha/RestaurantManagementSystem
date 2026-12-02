using System.Collections.Generic;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Services;
using RestaurantManagementSystem.UI;
using RestaurantManagementSystem.Enums;

namespace RestaurantManagementSystem;

class Program
{
    static void Main(string[] args)
    {
        MenuService menuService = new MenuService();
        OrderService orderService = new OrderService();

        // Adding Meals
        menuService.AddFoodItem(
            new Meal("Burger", 25, new List<string> { "Beef", "Cheese" }));

        menuService.AddFoodItem(
            new Meal("Pizza", 30, new List<string> { "Cheese" }));

        // Adding Drinks
        menuService.AddFoodItem(
            new Drink("Coffee", 10, DrinkSize.Medium));

        menuService.AddFoodItem(
            new Drink("Juice", 8, DrinkSize.Small));

        // Starting the Console UI
        ConsoleUI consoleUI = new ConsoleUI(menuService, orderService);

        consoleUI.ShowMainMenu();
    }
}