namespace StoreInventory;

public class Product
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public decimal TotalPrice()
    {
        return Price * Quantity;
    }

    public override string ToString()
    {
        return $"{Name} ({Category}) {Price:F2} лв. x {Quantity}";
    }
}