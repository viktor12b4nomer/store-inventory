namespace StoreInventory;

public static class Reports
{
    public static decimal TotalValue(List<Product> products)
    {
        return products.Sum(p => p.TotalPrice());
    }

    public static List<Product> LowStock(List<Product> products, int limit)
    {
        return products.Where(p => p.Quantity < limit).ToList();
    }

    public static List<Product> ByCategory(List<Product> products, string category)
    {
        return products
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public static Product? MostExpensive(List<Product> products)
    {
        return products.OrderByDescending(p => p.Price).FirstOrDefault();
    }
}