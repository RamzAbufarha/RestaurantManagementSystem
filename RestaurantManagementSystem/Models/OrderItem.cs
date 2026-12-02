using RestaurantManagementSystem.Enums;

namespace RestaurantManagementSystem.Models;

public class OrderItem
{
    private Item Item;
    private int Quantity;
    private PreparationStatus Status;

    public OrderItem(Item Item, int Quantity)
    {
        this.Item = Item;
        this.Quantity = Quantity;
        Status = PreparationStatus.Pending;
    }
    
    public int GetQuantity()
    {
        return Quantity;
    }

    public Item GetItem()
    {
        return Item;
    }

    public decimal GetPrice()
    {
        return Item.getPrice() * Quantity;
    }

    public PreparationStatus GetStatus()
    {
        return Status;
    }

    public void SetStatus(PreparationStatus status)
    {
        Status = status;
    }
}