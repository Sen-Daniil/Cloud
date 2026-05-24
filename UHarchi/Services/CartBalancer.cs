using UHarchi.Domain;

namespace UHarchi.Services;

public class CartBalancer
{
    private readonly UMarket _market;

    public CartBalancer(UMarket market)
    {
        _market = market ?? throw new ArgumentNullException(nameof(market));
    }

    public BalanceResult Balance<TFood>(OnlineCart<TFood> cart)
        where TFood : FoodProduct
    {
        if (cart is null) throw new ArgumentNullException(nameof(cart));

        var missing = cart.MissingNutrients().ToList();
        if (missing.Count == 0)
            return BalanceResult.AlreadyBalanced();

        var available = _market.GetFoodProducts<TFood>().ToList();
        var added = new List<TFood>();

        foreach (var nutrient in missing)
        {
            var candidate = available.FirstOrDefault(p => p.Nutrient == nutrient
                                                          && !cart.Contains(p));
            if (candidate is null)
            {
                return BalanceResult.Failed(
                    $"Невозможно сбалансировать корзину товарами категории " +
                    $"\"{typeof(TFood).Name}\": в U-Market отсутствует товар " +
                    $"с питательным элементом {nutrient}.");
            }
            cart.Add(candidate);
            added.Add(candidate);
        }

        return BalanceResult.Success(added.Cast<FoodProduct>().ToList());
    }
}

public class BalanceResult
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public IReadOnlyList<FoodProduct> AddedProducts { get; }

    private BalanceResult(bool success, string? message, IReadOnlyList<FoodProduct> added)
    {
        IsSuccess = success;
        Message = message;
        AddedProducts = added;
    }

    public static BalanceResult AlreadyBalanced() =>
        new(true, "Корзина уже сбалансирована.", Array.Empty<FoodProduct>());

    public static BalanceResult Success(IReadOnlyList<FoodProduct> added) =>
        new(true, "Корзина успешно сбалансирована.", added);

    public static BalanceResult Failed(string message) =>
        new(false, message, Array.Empty<FoodProduct>());
}
