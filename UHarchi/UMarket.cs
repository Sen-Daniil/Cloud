using UHarchi.Models;

namespace UHarchi;

/// <summary>
/// Каталог товаров U-Market СФУ. Ведёт учёт продовольственных и
/// непродовольственных товаров, а также предоставляет фильтрацию по видам.
/// </summary>
public class UMarket
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> Products => _products;

    public void Add(Product product) => _products.Add(product);

    /// <summary>Все продовольственные товары.</summary>
    public IEnumerable<FoodProduct> GetAllFood() => _products.OfType<FoodProduct>();

    /// <summary>Все непродовольственные товары.</summary>
    public IEnumerable<NonFoodProduct> GetAllNonFood() => _products.OfType<NonFoodProduct>();

    /// <summary>
    /// Фильтрация продовольственных товаров по выбранному виду.
    /// Используется обобщение для обеспечения типобезопасности.
    /// </summary>
    public IEnumerable<T> Filter<T>() where T : FoodProduct => _products.OfType<T>();
}
