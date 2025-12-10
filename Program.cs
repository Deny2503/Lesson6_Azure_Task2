using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.Azure.Cosmos;

class Program
{

    private const string DatabaseId = "CafeDB";
    private const string ContainerId = "MenuItems";

    static async Task Main(string[] args)
    {
        if (string.IsNullOrWhiteSpace(endpointUrl) || string.IsNullOrWhiteSpace(primaryKey))
        {
            Console.WriteLine("Заповни EndpointUrl і PrimaryKey в змінних середовища.");
            return;
        }

        try
        {
            using var client = new CosmosClient(endpointUrl, primaryKey);

            DatabaseResponse dbResponse = await client.CreateDatabaseIfNotExistsAsync(DatabaseId);
            Database database = dbResponse.Database;
            Console.WriteLine($"База даних '{DatabaseId}' готова.");

            ContainerResponse containerResponse = await database.CreateContainerIfNotExistsAsync(
                id: ContainerId,
                partitionKeyPath: "/itemId"
            );
            Microsoft.Azure.Cosmos.Container container = containerResponse.Container;
            Console.WriteLine($"Контейнер '{ContainerId}' готовий.");

            Console.WriteLine("=== CafeMenuDemo ===");

            await AddMenuItemsAsync(container);
            await QueryDrinksUnder5Async(container);

            Console.WriteLine("Готово. Натисни Enter для виходу...");
            Console.ReadLine();
        }
        catch (CosmosException ce)
        {
            Console.WriteLine($"CosmosException! StatusCode = {ce.StatusCode}");
            Console.WriteLine(ce.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Загальна помилка:");
            Console.WriteLine(ex);
        }
    }

    private static async Task AddMenuItemsAsync(Microsoft.Azure.Cosmos.Container container)
    {
        var item1 = new { itemId = "1", name = "Капучіно", category = "Напої", price = 3.5, ingredients = new[] { "кава", "молоко" } };
        var item2 = new { itemId = "2", name = "Чай зелений", category = "Напої", price = 2.0, ingredients = new[] { "чай", "вода" } };
        var item3 = new { itemId = "3", name = "Бургер", category = "Страви", price = 6.0, ingredients = new[] { "булка", "котлета", "овочі" } };
        var item4 = new { itemId = "4", name = "Лимонад", category = "Напої", price = 4.5, ingredients = new[] { "лимон", "вода", "цукор" } };
        var item5 = new { itemId = "5", name = "Стейк", category = "Страви", price = 12.0, ingredients = new[] { "мʼясо", "сіль" } };

        await container.CreateItemAsync(item1, new PartitionKey(item1.itemId));
        await container.CreateItemAsync(item2, new PartitionKey(item2.itemId));
        await container.CreateItemAsync(item3, new PartitionKey(item3.itemId));
        await container.CreateItemAsync(item4, new PartitionKey(item4.itemId));
        await container.CreateItemAsync(item5, new PartitionKey(item5.itemId));

        Console.WriteLine("Пункти меню додано.");
    }

    private static async Task QueryDrinksUnder5Async(Microsoft.Azure.Cosmos.Container container)
    {
        string sql = "SELECT * FROM c WHERE c.category = 'Напої' AND c.price < 5";
        Console.WriteLine("Запит: " + sql);

        var iterator = container.GetItemQueryIterator<dynamic>(sql);

        Console.WriteLine("Напої з ціною менше 5$:");
        bool any = false;
        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync();
            foreach (var item in page)
            {
                any = true;
                Console.WriteLine(item);
            }
        }

        if (!any)
        {
            Console.WriteLine("Нічого не знайдено.");
        }
    }
}
