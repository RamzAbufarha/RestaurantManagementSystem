using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Interfaces;

public interface IMenuService
{
    void DisplayMenu();
    void AddFoodItem(Item item);
    
    Item? GetFoodItemByName(string name);
}