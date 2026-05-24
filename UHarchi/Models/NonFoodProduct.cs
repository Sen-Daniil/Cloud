namespace UHarchi.Models;

/// <summary>
/// Непродовольственный товар. В онлайн корзину добавляться не может.
/// </summary>
public class NonFoodProduct : Product
{
    public NonFoodProduct(string name, decimal price) : base(name, price) { }
}
