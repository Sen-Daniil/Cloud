using UHarchi.Domain;
using UHarchi.Services;

var market = new UMarket();

// Непродовольственные товары
market.Add(new NonFoodProduct("Тетрадь", 50m, "Канцелярия"));
market.Add(new NonFoodProduct("Ручка", 30m, "Канцелярия"));

// Снеки
market.Add(new Snack("Чипсы Lay's",           90m, Nutrient.Fat));
market.Add(new Snack("Шоколадный батончик",   70m, Nutrient.Carbohydrate));
market.Add(new Snack("Сухарики",              45m, Nutrient.Carbohydrate));
market.Add(new Snack("Протеиновый батончик", 150m, Nutrient.Protein));

// Полуфабрикаты
market.Add(new SemiFinishedProduct("Пельмени",           250m, Nutrient.Protein));
market.Add(new SemiFinishedProduct("Картофель фри",      180m, Nutrient.Carbohydrate));
market.Add(new SemiFinishedProduct("Котлета куриная",    220m, Nutrient.Protein));
market.Add(new SemiFinishedProduct("Масло сливочное",    160m, Nutrient.Fat));

// Продукты для приготовления
market.Add(new CookingIngredient("Гречка",  80m,  Nutrient.Carbohydrate));
market.Add(new CookingIngredient("Курица", 320m,  Nutrient.Protein));
market.Add(new CookingIngredient("Масло подсолнечное", 140m, Nutrient.Fat));

Console.WriteLine("=== U-Market СФУ: продовольственные товары ===");
foreach (var f in market.GetAllFoodProducts())
    Console.WriteLine($"  {f}");

// Сценарий: студент формирует корзину исключительно из снеков
Console.WriteLine("\n=== Корзина из снеков ===");
var snackCart = new OnlineCart<Snack>();
snackCart.Add(new Snack("Чипсы Lay's",         90m, Nutrient.Fat));
snackCart.Add(new Snack("Шоколадный батончик", 70m, Nutrient.Carbohydrate));

// snackCart.Add(new NonFoodProduct(...));         // не скомпилируется
// snackCart.Add(new SemiFinishedProduct(...));    // не скомпилируется
// snackCart.Add(new CookingIngredient(...));      // не скомпилируется

foreach (var item in snackCart) Console.WriteLine($"  + {item}");
Console.WriteLine($"  Не хватает: {string.Join(", ", snackCart.MissingNutrients())}");

var balancer = new CartBalancer(market);
var result = balancer.Balance(snackCart);
Console.WriteLine($"\n  {result.Message}");
foreach (var added in result.AddedProducts)
    Console.WriteLine($"  >> добавлен: {added}");

Console.WriteLine($"\n  Итоговая корзина (баланс = {snackCart.IsBalanced}):");
foreach (var item in snackCart) Console.WriteLine($"    - {item}");
Console.WriteLine($"  Сумма: {snackCart.TotalPrice:F2} ₽");

// Сценарий: корзина из всех продовольственных товаров
Console.WriteLine("\n=== Корзина из всех продовольственных товаров ===");
var anyFoodCart = new OnlineCart<FoodProduct>();
anyFoodCart.Add(new Snack("Сухарики", 45m, Nutrient.Carbohydrate));
anyFoodCart.Add(new SemiFinishedProduct("Масло сливочное", 160m, Nutrient.Fat));
foreach (var item in anyFoodCart) Console.WriteLine($"  + {item}");

var result2 = balancer.Balance(anyFoodCart);
Console.WriteLine($"\n  {result2.Message}");
foreach (var added in result2.AddedProducts)
    Console.WriteLine($"  >> добавлен: {added}");

// Сценарий: невозможно сбалансировать
Console.WriteLine("\n=== Корзина категории, которую нельзя сбалансировать ===");
var emptyMarket = new UMarket();
emptyMarket.Add(new Snack("Чипсы", 90m, Nutrient.Fat));
var failCart = new OnlineCart<Snack>();
failCart.Add(new Snack("Чипсы", 90m, Nutrient.Fat));
var failResult = new CartBalancer(emptyMarket).Balance(failCart);
Console.WriteLine($"  {failResult.Message}");
