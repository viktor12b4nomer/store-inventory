namespase StoreInventory;

public static class Sorter
{
    public static List<Product> SortByName(List<Product> product)
    {
        return product.OrderBy(p=>p.Name).ToList();
    }
}