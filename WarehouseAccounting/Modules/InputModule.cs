using System;

namespace WarehouseAccounting.Modules
{
    public static class InputModule // ввод и проверка данных
    {

        public static int ReadProductId()
        {
            while (true)
            {
                Console.Write("Введите ID товара: ");

                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int id) && id > 0)
                {
                    return id;
                }

                Console.WriteLine("Ошибка! Введите положительный целочисленный ID.");
            }
        }

        public static string ReadProductName()
        {
            while (true)
            {
                Console.Write("Введите название товара: ");
                string name = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
                Console.WriteLine("Название товара не может быть пустым.");
            }
        }

        public static int ReadProductQuantity()
        {
            while (true)
            {
                Console.Write("Введите количество товара: ");
                string input = Console.ReadLine() ?? "";
                if (int.TryParse(input, out int quantity) && quantity > 0)
                {
                    return quantity;
                }
                Console.WriteLine("Ошибка! Введите целое положительное число.");
            }
        }

        public static string ReadSearchMode() // метод выбора способа поиска
        {
            while (true)
            {
                Console.WriteLine("Как найти товар?");
                Console.WriteLine("1. По ID");
                Console.WriteLine("2. По названию");
                Console.Write("Выберите способ поиска: ");

                string mode = Console.ReadLine() ?? "";

                if (mode == "1" || mode == "2")
                {
                    return mode;
                }

                Console.WriteLine("Ошибка! Выберите 1 или 2.");
            }
        }

        public static string ReadSearchQuery() // метод ввода поискового запроса
        {
            while (true)
            {
                Console.Write("Введите название или его часть: ");

                string query = (Console.ReadLine() ?? "").Trim();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    return query;
                }

                Console.WriteLine("Поисковый запрос не может быть пустым.");
            }
        }




    }
}

