using RestaurantManagementSystem.Enums;

namespace RestaurantManagementSystem.Models;


public class Drink : Item
{
    private DrinkSize Size;

    public Drink(string name, decimal price, DrinkSize size) 
        : base(name, price)
    {
        Size = size;
    }

   
    public override string GetDetails()
    {
        return $"Drink: {getName()}, " +
               $"Size: {Size}, " +
               $"Price: {getPrice()}";
    }
}