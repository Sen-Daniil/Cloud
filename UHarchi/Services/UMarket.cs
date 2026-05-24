using UHarchi.Domain;

namespace UHarchi.Services;

public class UMarket
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> Products => _products;

    public void Add(Product product)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));
        _products.Add(product);
    }

    public IEnumerable<NonFoodProduct> GetNonFoodProducts() =>
        _products.OfType<NonFoodProduct>();

    public IEnumerable<FoodProduct> GetAllFoodProducts() =>
        _products.OfType<FoodProduct>();

    public IEnumerable<TFood> GetFoodProducts<TFood>() where TFood : FoodProduct =>
        _products.OfType<TFood>();
}
