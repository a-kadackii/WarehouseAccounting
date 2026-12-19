
using System.Text.Json;
using WarehouseAccounting.Models;
using WarehouseAccounting.Interfaces;

namespace WarehouseAccounting.Modules;
public class StorageModule : IStorage  // класс сохранения и получения данных : интерфейс
{
    private readonly string _filePath; //здесь хранится путь к файлу json
    private readonly JsonSerializerOptions _options = new() // здесь происходит преобразование объектов C# в формат json
    {
        WriteIndented = true // форматирование, означающее что json нужно записывать с отступами и переносами
    };
   
    public StorageModule(string filePath = "warehouse.json") // конструктор, который позхволяет указать другое имя файла для удобного тестирования будущих нововедений не затрагивая основную программу.
    {
        _filePath = filePath;
    }

    public WarehouseData Load() // загружает сохраненные данные из warehouse.json
    {
        try
        {
            if (!File.Exists(_filePath)) // проверяет, существует ли файл по указанному пути _file_path
            {
                return new WarehouseData();
            }
            string json = File.ReadAllText(_filePath); // считывает весь текст с _filepath и записывает его в переменную json, но мы пока не можем обратиться к этой переменной за объектами С#

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException("Файл существует, но не содержит данных.");
            }
            WarehouseData? data = JsonSerializer.Deserialize<WarehouseData>(json); // JsonSerializer - класс для преобразования объектов С# в json и обратно. deserialize - метод десериализации. 

            if (data == null)
            {
                throw new JsonException(
                    "Файл не содержит объекта склада");
            }
            return data;

        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"Некорректные данные JSON в файле '{_filePath}'", ex);
        }
        catch (InvalidDataException ex)
        {
            throw new InvalidOperationException(
                $"Ошибка данных в файле '{_filePath}': {ex.Message}",
                ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException(
                $"Ошибка чтения файла'{_filePath}': {ex.Message}", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException(
                $"Нет доступа к файлу '{_filePath}': {ex.Message}",
                ex);
        }
    }
    public void Save(WarehouseData data) // запись текущих данных склада из оперативной памяти в warehouse.json
    {
        try
        {
            string json = JsonSerializer.Serialize(data, _options); // преобразование данных data в строки json и запись в переменную json
            File.WriteAllText(_filePath, json); // запись данных в _filepath из переменной json
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException(
                $"Ошибка сохранения файла '{_filePath}': {ex.Message}",
                ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException(
                $"Нет доступа к файлу '{_filePath}': {ex.Message}",
                ex);
        }
    }
}