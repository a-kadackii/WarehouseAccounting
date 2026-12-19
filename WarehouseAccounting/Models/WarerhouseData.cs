
using System.Collections.Generic;

namespace WarehouseAccounting.Models;

public class WarehouseData
{
    public List<Product> Products { get; set; }
        = new List<Product>();

    public List<WarehouseOperation> Operations { get; set; }
        = new List<WarehouseOperation>();
}
