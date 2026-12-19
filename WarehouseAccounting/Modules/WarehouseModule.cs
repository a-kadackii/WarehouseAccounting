using System;
using System.Net.NetworkInformation;
using WarehouseAccounting.Models;

namespace WarehouseAccounting.Modules;

public static class WarehouseModule // модуль отвечающий за бизнес логику складского учёта
{
    public static Product CreateProduct(int id, string name) // создание нового товара с нулевым остатком
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Некорректные данные товара.");
        }

        Product product = new Product();

        product.Id = id;
        product.Name = name;
        product.Quantity = 0;

        return product;
    }

    public static bool ReceiveProduct(
        Product product,
        int quantity,
        List<WarehouseOperation> operations) // поступление товара на склад
    {
        if (quantity <= 0 || quantity > int.MaxValue - product.Quantity)
        {
            return false;
        }
        int previousQuantity = product.Quantity;
        int newQuantity = previousQuantity + quantity;

        WarehouseOperation operation = new WarehouseOperation
        {
            Id = GetNextOperationId(operations),
            ProductId = product.Id,
            Type = OperationType.Receipt,
            Quantity = quantity,
            DateTime = DateTime.Now,
            PreviousQuantity = previousQuantity,
            NewQuantity = newQuantity
        };

        product.Quantity = newQuantity;
        operations.Add(operation);

        return true;
    }

    public static bool IssueProduct(
    Product product,
    int quantity,
    List<WarehouseOperation> operations) // выдача товара со склада
    {
        if (quantity <= 0 || quantity > product.Quantity)
        {
            return false;
        }

        int previousQuantity = product.Quantity;
        int newQuantity = previousQuantity - quantity;

        WarehouseOperation operation = new WarehouseOperation
        {
            Id = GetNextOperationId(operations),
            ProductId = product.Id,
            Type = OperationType.Issue,
            Quantity = quantity,
            DateTime = DateTime.Now,
            PreviousQuantity = previousQuantity,
            NewQuantity = newQuantity
        };

        product.Quantity = newQuantity;
        operations.Add(operation);

        return true;
    }

    public static Product? FindProductById(List<Product> products, int id) // поиск товара по идентификатору
    {
        foreach (Product product in products)
        {
            if (product.Id == id)
            {
                return product;
            }
        }

        return null;
    }

    public static List<Product> FindProductsByName( // метод поиска товара по его названию
        List<Product> products, string name) // products - список с названиями товаров, name - название или часть названия которые ввел пользователь
    {
        List<Product> foundProducts = new List<Product>(); // список, в который будут добавляться товары, в названии которых есть name

        if (string.IsNullOrWhiteSpace(name))
        {
            return foundProducts;
        }

        foreach (Product product in products)
        {
            if (product.Name.Contains(
                name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                foundProducts.Add(product);
            }
        }

        return foundProducts;
    }
    public static int GetNextProductId(List<Product> products)
    {
        int maxId = 0;

        foreach (Product product in products)
        {
            if (product.Id > maxId)
            {
                maxId = product.Id;
            }
        }

        if (maxId == int.MaxValue)
        {
            throw new InvalidOperationException(
                "Невозможно создать новый ID товара.");
        }

        return maxId + 1;
    }
    public static int GetNextOperationId(
    List<WarehouseOperation> operations)
    {
        int maxId = 0;

        foreach (WarehouseOperation operation in operations)
        {
            if (operation.Id > maxId)
            {
                maxId = operation.Id;
            }
        }

        if (maxId == int.MaxValue)
        {
            throw new InvalidOperationException(
                "Невозможно создать новый ID операции.");
        }

        return maxId + 1;
    }
}

