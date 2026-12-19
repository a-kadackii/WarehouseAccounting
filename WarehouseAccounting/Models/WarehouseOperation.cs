using System;

namespace WarehouseAccounting.Models;

public class WarehouseOperation
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public OperationType Type { get; set; }
    public int Quantity { get; set; }
    public DateTime DateTime { get; set; }
    public int PreviousQuantity { get; set; }
    public int NewQuantity { get; set; }
}
