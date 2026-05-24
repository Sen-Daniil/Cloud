using UHarchi.Models;

namespace UHarchi;

/// <summary>
/// Типобезопасная онлайн корзина. Параметр T ограничен наследниками FoodProduct,
/// поэтому в корзину невозможно добавить непродовольственный товар на этапе
/// компиляции. Если T — конкретный вид (например, Snack), то при балансировке
/// корзина будет дополняться товарами только этого вида.
/// </summary>
public class Cart<T> where T : FoodProduct
{
    private readonly List<T> _items = new();

    public IReadOnlyList<T> Items => _items;

    public decimal TotalPrice => _items.Sum(i => i.Price);

    public void Add(T item) => _items.Add(item);

    public bool Remove(T item) => _items.Remove(item);

    public void Clear() => _items.Clear();

    /// <summary>
    /// Балансировка корзины: добавляет из переданного источника товаров
    /// (отфильтрованного по виду T) такие продукты, которые покрывают
    /// недостающие питательные элементы (белки / жиры / углеводы).
    /// </summary>
    /// <param name="market">U-Market СФУ — источник товаров той же категории T.</param>
    /// <param name="message">Сообщение о результате балансировки.</param>
    /// <returns>true — корзина успешно сбалансирована; false — невозможно сбалансировать.</returns>
    public bool Balance(UMarket market, out string message)
    {
        // Берём кандидатов на пополнение только из выбранной категории T.
        var candidates = market.Filter<T>().ToList();

        var presentNutrients = _items.Select(i => i.Nutrient).ToHashSet();
        var allNutrients = Enum.GetValues<NutritionalElement>();
        var missing = allNutrients.Where(n => !presentNutrients.Contains(n)).ToList();

        if (missing.Count == 0)
        {
            message = "Корзина уже сбалансирована.";
            return true;
        }

        foreach (var nutrient in missing)
        {
            var candidate = candidates.FirstOrDefault(p =>
                p.Nutrient == nutrient && !_items.Contains(p));

            if (candidate is null)
            {
                message = $"Невозможно сбалансировать корзину товарами категории " +
                          $"'{typeof(T).Name}': не найден продукт с элементом {nutrient}.";
                return false;
            }

            _items.Add(candidate);
        }

        message = "Корзина успешно сбалансирована по белкам, жирам и углеводам.";
        return true;
    }
}
