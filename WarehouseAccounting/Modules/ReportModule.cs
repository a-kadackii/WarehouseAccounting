using WarehouseAccounting.Models;

namespace WarehouseAccounting.Modules;

public static class ReportModule
{
    // Вывод списка товаров
    public static void ShowProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Склад пуст.");
            return;
        }

        foreach (Product product in products)
        {
            Console.WriteLine(
                $"ID: {product.Id}, " +
                $"Название: {product.Name}, " +
                $"Остаток: {product.Quantity}");
        }
    }

    // Вывод истории складских операций
    public static void ShowOperations(WarehouseData data)
    {
        Console.WriteLine();
        Console.WriteLine("=== ИСТОРИЯ СКЛАДСКИХ ОПЕРАЦИЙ ===");

        if (data.Operations.Count == 0)
        {
            Console.WriteLine("История операций пуста.");
            return;
        }

        foreach (WarehouseOperation operation in data.Operations)
        {
            Product? product = WarehouseModule.FindProductById(
                data.Products, operation.ProductId);

            string productName;

            if (product != null)
            {
                productName = product.Name;
            }
            else
            {
                productName = $"Товар с ID {operation.ProductId}";
            }

            string operationName =
                operation.Type == OperationType.Receipt
                    ? "Поступление"
                    : "Выдача";

            string sign =
                operation.Type == OperationType.Receipt
                    ? "+"
                    : "-";

            Console.WriteLine(
                $"{operation.DateTime:dd.MM.yyyy HH:mm} | " +
                $"№{operation.Id} | " +
                $"{productName} (ID: {operation.ProductId}) | " +
                $"{operationName}: {sign}{operation.Quantity} | " +
                $"Было:{operation.PreviousQuantity} Стало:{operation.NewQuantity}");
        }
    }
}
