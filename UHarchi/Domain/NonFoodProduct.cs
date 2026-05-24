namespace UHarchi.Domain;

public class NonFoodProduct : Product
{
    public string Category { get; }

    public NonFoodProduct(string name, decimal price, string category)
        : base(name, price)
    {
        Category = category;
    }
}
