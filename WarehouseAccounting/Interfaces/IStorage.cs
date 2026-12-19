using WarehouseAccounting.Models;

namespace WarehouseAccounting.Interfaces;

public interface IStorage // Определяет какие методы для работы должны существовать.
                          // Это интерфейс, который устанавливает требования  к
                          // модулю хранения данных
{
    WarehouseData Load(); // класс реализующий интерфейс должен  предоставить метод с
                          // названаием load(), без входных параметров, с возвращаемым значением
                          // типа WarehouseData
    void Save(WarehouseData data); // принимает объект типа WarehouseData, ничего не возвращает (void)
} 