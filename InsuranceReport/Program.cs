using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

[AttributeUsage(AttributeTargets.Property)]
public class HideInReportAttribute : Attribute { }

public class Car
{
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }

    [HideInReport]
    public string Risk { get; set; } = "Средний";
}

public class Animal
{
    public string Species { get; set; }
    public string Name { get; set; }
    public double Weight { get; set; }
    public double Age { get; set; }

    [HideInReport]
    public string Risk { get; set; } = "Низкий";
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    [HideInReport]
    public string Risk { get; set; } = "Высокий";
}

public class ConsoleReport
{
    public void GenerateReport<T>(IEnumerable<T> collection, IEnumerable<string> propertiesToExclude, string format)
    {
        if (collection == null || !collection.Any())
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        // получение типа
        Type type = typeof(T);

        // получение всех свойств типа по фильтрации BindingFlags
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !Attribute.IsDefined(p, typeof(HideInReportAttribute)))
            .ToList();

        if (propertiesToExclude != null)
        {
            properties = properties.Where(p => !propertiesToExclude.Contains(p.Name)).ToList();
        }

        foreach (var item in collection)
        {
            Console.WriteLine($"Тип объекта: {type.Name}");
            if (format == "Vertical")
            {
                PrintVertical(item, properties);
            }
            else if (format == "Horizontal")
            {
                PrintHorizontal(item, properties);
            }
            Console.WriteLine("---");
        }
    }

    private void PrintVertical(object item, List<PropertyInfo> properties)
    {
        foreach (var prop in properties)
        {
            string value = GetPropertyValue(item, prop);
            Console.WriteLine($"  {prop.Name} ({prop.PropertyType.Name}): {value}");
        }
    }

    private void PrintHorizontal(object item, List<PropertyInfo> properties)
    {
        var values = new List<string>();
        foreach (var prop in properties)
        {
            string value = GetPropertyValue(item, prop);
            values.Add($"{prop.Name}={value}");
        }
        Console.WriteLine($"  {string.Join(", ", values)}");
    }

    private string GetPropertyValue(object item, PropertyInfo prop)
    {
        try
        {
            object value = prop.GetValue(item);
            if (value == null)
            {
                return "Значение отсутствует";
            }
            else
            {
                return value.ToString();
            }
        }
        catch
        {
            return "Ошибка получения значения";
        }
    }
}

class Program
{
    static void Main()
    {
        ConsoleReport report = new ConsoleReport();

        List<Car> cars = new List<Car>();
        List<Person> people = new List<Person>();
        List<Animal> animals = new List<Animal>();

        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== СИСТЕМА ГЕНЕРАЦИИ ОТЧЕТОВ ===");
            Console.WriteLine("Выберите тип объектов для отчета:");
            Console.WriteLine("1. Автомобили (Car)");
            Console.WriteLine("2. Люди (Person)");
            Console.WriteLine("3. Животные (Animal)");
            Console.WriteLine("4. Выход");
            Console.Write("\nВаш выбор: ");

            string choice = Console.ReadLine();
            if (choice == "4")
            {
                exit = true;
                break;
            }

            object selectedCollection = null;
            string collectionName = "";
            Type type = null;

            switch (choice)
            {
                case "1":
                    selectedCollection = cars;
                    collectionName = "Автомобили (Car)";
                    type = typeof(Car);
                    break;
                case "2":
                    selectedCollection = people;
                    collectionName = "Люди (Person)";
                    type = typeof(Person);
                    break;
                case "3":
                    selectedCollection = animals;
                    collectionName = "Животные (Animal)";
                    type = typeof(Animal);
                    break;
                default:
                    Console.WriteLine("Неверный выбор! Нажмите любую клавишу...");
                    Console.ReadKey();
                    continue;
            }

            // Меню по работе с выбранной коллекцией
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine($"Выбрано: {collectionName}");
                Console.WriteLine($"В коллекции сейчас: {((System.Collections.ICollection)selectedCollection).Count} объект(ов)");
                Console.WriteLine("\n1. Добавить объект");
                Console.WriteLine("2. Очистить коллекцию");
                Console.WriteLine("3. Сгенерировать отчет");
                Console.WriteLine("4. Назад");
                Console.Write("\nВаш выбор: ");

                string action = Console.ReadLine();

                if (action == "1")
                {
                    object newItem = CreateObjectInteractively(type);
                    if (newItem != null)
                    {
                        ((System.Collections.IList)selectedCollection).Add(newItem);
                        Console.WriteLine("\nОбъект добавлен. Нажмите Enter...");
                        Console.ReadLine();
                    }
                }
                else if (action == "2")
                {
                    ((System.Collections.IList)selectedCollection).Clear();
                    Console.WriteLine("\nКоллекция очищена. Нажмите Enter...");
                    Console.ReadLine();
                }
                else if (action == "3")
                {
                    RunReport(report, selectedCollection, collectionName, type);
                }
                else if (action == "4")
                {
                    back = true;
                }
                else
                {
                    Console.WriteLine("Неверный выбор! Нажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }
    }

    // Создание объекта через рефлексию: спрашиваем значения у пользователя
    static object CreateObjectInteractively(Type type)
    {
        Console.Clear();
        Console.WriteLine($"Создание нового объекта типа {type.Name}");
        Console.WriteLine("Подсказка: оставьте поле пустым, чтобы значение осталось по умолчанию (или null для строк).\n");

        object instance;
        try
        {
            instance = Activator.CreateInstance(type);
        }
        catch
        {
            Console.WriteLine("Не удалось создать экземпляр (нет конструктора без параметров).");
            Console.ReadLine();
            return null;
        }

        // Свойства для ввода: пропускаем те, что помечены [HideInReport] (например, Risk)
        var writableProps = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite && !Attribute.IsDefined(p, typeof(HideInReportAttribute)))
            .ToList();

        foreach (var prop in writableProps)
        {
            Console.Write($"  {prop.Name} ({prop.PropertyType.Name}): ");
            string input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                // Оставляем значение по умолчанию
                continue;
            }

            try
            {
                object converted = ConvertValue(input, prop.PropertyType);
                prop.SetValue(instance, converted);
            }
            catch
            {
                Console.WriteLine($"  Не удалось преобразовать значение для {prop.Name}, оставлено по умолчанию.");
            }
        }

        return instance;
    }

    static object ConvertValue(string input, Type targetType)
    {
        if (targetType == typeof(string)) return input;

        Type underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (underlying == typeof(int)) return int.Parse(input);
        if (underlying == typeof(long)) return long.Parse(input);
        if (underlying == typeof(double))
            return double.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
        if (underlying == typeof(decimal))
            return decimal.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
        if (underlying == typeof(float))
            return float.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
        if (underlying == typeof(bool)) return bool.Parse(input);
        if (underlying == typeof(DateTime)) return DateTime.Parse(input);

        // На крайний случай — попытка через Convert
        return Convert.ChangeType(input, underlying, System.Globalization.CultureInfo.InvariantCulture);
    }

    static void RunReport(ConsoleReport report, object selectedCollection, string collectionName, Type type)
    {
        Console.Clear();
        Console.WriteLine($"Выбрано: {collectionName}");

        Console.WriteLine("\nВыберите формат вывода:");
        Console.WriteLine("1. Вертикальный (каждое свойство с новой строки)");
        Console.WriteLine("2. Горизонтальный (все свойства в одной строке)");
        Console.Write("\nВаш выбор: ");
        string formatChoice = Console.ReadLine();
        string format = formatChoice == "1" ? "Vertical" : "Horizontal";

        Console.Clear();
        Console.WriteLine($"Выбрано: {collectionName}");
        Console.WriteLine($"Формат: {(format == "Vertical" ? "Вертикальный" : "Горизонтальный")}");

        var availableProperties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !Attribute.IsDefined(p, typeof(HideInReportAttribute)))
            .ToList();

        Console.WriteLine("\nДоступные свойства для вывода:");
        for (int i = 0; i < availableProperties.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {availableProperties[i].Name}");
        }

        Console.WriteLine("\nВведите номера свойств, которые нужно исключить (через пробел)");
        Console.WriteLine("Если не хотите исключать ничего, просто нажмите Enter:");
        Console.Write("> ");
        string excludeInput = Console.ReadLine();

        List<string> propertiesToExclude = new List<string>();
        if (!string.IsNullOrWhiteSpace(excludeInput))
        {
            string[] numbers = excludeInput.Split(' ');
            foreach (string num in numbers)
            {
                if (string.IsNullOrWhiteSpace(num)) continue;
                if (int.TryParse(num, out int index) && index >= 1 && index <= availableProperties.Count)
                {
                    propertiesToExclude.Add(availableProperties[index - 1].Name);
                }
            }
        }

        if (propertiesToExclude.Any())
        {
            Console.WriteLine($"\nИсключенные свойства: {string.Join(", ", propertiesToExclude)}");
        }
        else
        {
            Console.WriteLine("\nСвойства не исключаются");
        }

        Console.WriteLine("\n=== ОТЧЕТ ===\n");

        if (selectedCollection is List<Car> carList)
        {
            report.GenerateReport(carList, propertiesToExclude, format);
        }
        else if (selectedCollection is List<Person> personList)
        {
            report.GenerateReport(personList, propertiesToExclude, format);
        }
        else if (selectedCollection is List<Animal> animalList)
        {
            report.GenerateReport(animalList, propertiesToExclude, format);
        }

        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
}
