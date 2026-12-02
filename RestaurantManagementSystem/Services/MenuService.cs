using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Services;

public class MenuService : IMenuService
{
    private List<Item> FoodItems;

    public MenuService()
    {
        FoodItems = new List<Item>();
    }

    public void DisplayMenu()
    {
        foreach (Item foodItem in FoodItems)
        {
            Console.WriteLine(foodItem.GetDetails());
        }
    }
    
    public void AddFoodItem(Item item)
    {
        FoodItems.Add(item);
    }
    
    public Item? GetFoodItemByName(string name)
    {
        foreach (Item item in FoodItems)
        {
            if (item.getName().Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }

        return null;
    }
    
}