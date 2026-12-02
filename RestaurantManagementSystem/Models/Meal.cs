namespace RestaurantManagementSystem.Models;
using System.Collections.Generic;

public class Meal : Item
{
    
    private List<string> Ingredients;
    
    public Meal(string name, decimal price, List<string> ingredients)
        : base(name, price)
    {
        Ingredients = new List<string>(ingredients);
    }

    public override string GetDetails()
    {
        string details = "Meal: " + getName()
                                  + ", Price: " + getPrice()
                                  + ", Ingredients: ";

        foreach (string ingredient in Ingredients)
        {
            details += ingredient + " ";
        }

        return details;
    }

    
    
}