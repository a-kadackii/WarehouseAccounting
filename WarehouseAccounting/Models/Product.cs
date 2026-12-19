using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseAccounting.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int Quantity { get; set; }
}