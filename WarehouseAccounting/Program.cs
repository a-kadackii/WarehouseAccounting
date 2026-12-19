
using WarehouseAccounting.Models;
using WarehouseAccounting.Modules;
using WarehouseAccounting.Interfaces;

try
{
    // Создаем хранилище и загружаем данные склада через интерфейс
    IStorage storage = new StorageModule("warehouse-test-20.json");
    WarehouseData data = storage.Load();

    bool exit = false;

    while (!exit)
    {
        Console.WriteLine();
        Console.WriteLine("=== УЧЁТ ТОВАРОВ НА СКЛАДЕ ===");
        Console.WriteLine("1. Создать товар");
        Console.WriteLine("2. Показать товары");
        Console.WriteLine("3. Поступление товара");
        Console.WriteLine("4. Выдача товара");
        Console.WriteLine("5. История операций");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":// создать товар
                {
                    string name = InputModule.ReadProductName();

                    int nextId =
                        WarehouseModule.GetNextProductId(data.Products);

                    Product product = WarehouseModule.CreateProduct(
                        nextId, name);

                    data.Products.Add(product);

                    storage.Save(data);

                    Console.WriteLine(
                        $"Карточка товара создана. ID: {product.Id}");

                    break;
                }

            case "2": //номенклатура товаров
                {
                    Console.WriteLine("=== ТОВАРЫ НА СКЛАДЕ ===");
                    ReportModule.ShowProducts(data.Products);
                    break;
                }

            case "3": // поступление товара
                {
                    Product? receiptProduct = SelectProduct(data.Products);

                    if (receiptProduct == null)
                    {
                        break;
                    }
                    Console.WriteLine($"Выбранный товар: {receiptProduct.Name}");

                    int receiptQuantity = InputModule.ReadProductQuantity();

                    bool receiptResult = WarehouseModule.ReceiveProduct(
                        receiptProduct, receiptQuantity, data.Operations);

                    if (receiptResult)
                    {
                        storage.Save(data);
                        Console.WriteLine("Поступление зарегистрировано.");
                    }
                    else
                    {
                        Console.WriteLine("Не удалось зарегистрировать поступление.");
                    }

                    break;
                }

            case "4": // выдача товара
                {
                    Product? issueProduct = SelectProduct(data.Products);

                    if (issueProduct == null)
                    {
                        break;
                    }

                    int issueQuantity = InputModule.ReadProductQuantity();

                    bool issueResult = WarehouseModule.IssueProduct(
                        issueProduct, issueQuantity, data.Operations);

                    if (issueResult)
                    {
                        storage.Save(data);
                        Console.WriteLine("Выдача зарегистрирована.");
                    }
                    else
                    {
                        Console.WriteLine("Недостаточно товара для выдачи.");
                    }

                    break;
                }

            case "5": // история операций
                {
                    ReportModule.ShowOperations(data);
                    break;
                }

            case "0": // закрыть программу
                {
                    exit = true;
                    Console.WriteLine("Завершение программы.");
                    break;
                }

            default:
                {
                    Console.WriteLine("Неизвестная команда.");
                    break;
                }
        }
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine();
    Console.WriteLine($"Ошибка: {ex.Message}");
    Console.WriteLine(
        "Работа программы остановлена. Проверьте данные.");
}

// Выбор товара по ID или названию
static Product? SelectProduct(List<Product> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("Склад пуст.");
        return null;
    }

    string searchMode = InputModule.ReadSearchMode();

    // Поиск по ID
    if (searchMode == "1")
    {
        int id = InputModule.ReadProductId();

        Product? foundProduct =
            WarehouseModule.FindProductById(products, id);

        if (foundProduct == null)
        {
            Console.WriteLine("Товар не найден.");
        }

        return foundProduct;
    }

    // Поиск по названию
    string query = InputModule.ReadSearchQuery();

    List<Product> foundProducts =
        WarehouseModule.FindProductsByName(products, query);

    if (foundProducts.Count == 0)
    {
        Console.WriteLine("По вашему запросу ничего не найдено.");
        return null;
    }

    Console.WriteLine("Найденные товары:");
    ReportModule.ShowProducts(foundProducts);

    int selectedId = InputModule.ReadProductId();

    Product? selectedProduct =
        WarehouseModule.FindProductById(
            foundProducts, selectedId);

    if (selectedProduct == null)
    {
        Console.WriteLine(
            "Выбранный ID отсутствует среди найденных товаров.");
    }

    return selectedProduct;
}

