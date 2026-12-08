namespace StoreInventory;

public class Inventory
{
    private List<Product> products = new();

    public int Count => products.Count;

    public List<Product> GetAll()
    {
        return products;
    }

    public Product? Find(string name)
    {
        foreach (var p in products)
        {
            if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                return p;
        }
        return null;
    }

    public void Add(Product product)
    {
        var existing = Find(product.Name);
        if (existing != null)
        {
            existing.Quantity += product.Quantity;
        }
        else
        {
            products.Add(product);
        }
    }

    public bool Remove(string name)
    {
        var existing = Find(name);
        if (existing != null)
        {
            products.Remove(existing);
            return true;
        }
        return false;
    }
}