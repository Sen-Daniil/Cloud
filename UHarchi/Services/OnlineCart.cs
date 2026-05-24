using System.Collections;
using UHarchi.Domain;

namespace UHarchi.Services;

public class OnlineCart<TFood> : IEnumerable<TFood>
    where TFood : FoodProduct
{
    private readonly List<TFood> _items = new();

    public IReadOnlyList<TFood> Items => _items;

    public int Count => _items.Count;

    public decimal TotalPrice => _items.Sum(p => p.Price);

    public void Add(TFood product)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));
        _items.Add(product);
    }

    public bool Remove(TFood product) => _items.Remove(product);

    public void Clear() => _items.Clear();

    public bool Contains(Nutrient nutrient) => _items.Any(p => p.Nutrient == nutrient);

    public IEnumerable<Nutrient> MissingNutrients()
    {
        foreach (Nutrient n in Enum.GetValues<Nutrient>())
            if (!Contains(n)) yield return n;
    }

    public bool IsBalanced => !MissingNutrients().Any();

    public IEnumerator<TFood> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
