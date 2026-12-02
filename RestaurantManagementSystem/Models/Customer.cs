namespace RestaurantManagementSystem.Models;

public class Customer
{
    private static int nextID = 1;

    private int CustomerNumber;
    private string Name;
    private string Phone;

    public Customer(string name, string phone)
    {
        CustomerNumber = nextID++;
        Name = name;
        Phone = phone;
    }

    public int GetCustomerId()
    {
        return CustomerNumber;
    }

    public string GetName()
    {
        return Name;
    }

    public string GetPhone()
    {
        return Phone;
    }
}