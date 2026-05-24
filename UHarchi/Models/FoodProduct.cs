namespace UHarchi.Models;

/// <summary>
/// Продовольственный товар. Только такие товары могут попадать в онлайн корзину.
/// Содержит ровно один питательный элемент (упрощение из ТЗ).
/// </summary>
public abstract class FoodProduct : Product
{
    public NutritionalElement Nutrient { get; }

    protected FoodProduct(string name, decimal price, NutritionalElement nutrient)
        : base(name, price)
    {
        Nutrient = nutrient;
    }

    public override string ToString() => $"{Name} ({Price:0.00} руб., {Nutrient})";
}
