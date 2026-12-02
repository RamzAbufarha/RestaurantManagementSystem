namespace RestaurantManagementSystem.Models;

public abstract class Item
{
    private static int nextID = 1;
    
    private int ID;
    private string Name;
    private decimal Price;
    
    protected Item(string name, decimal price)
    {
        ID = nextID++;

        Name = name;
        Price = price;
    }

    public int getID()
    {
        return ID;
    }

    public string getName()
    {
        return Name;
    }

    public decimal getPrice()
    {
        return Price;
    }
    
    public abstract string GetDetails();
}