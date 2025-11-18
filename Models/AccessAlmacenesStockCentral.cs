using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessAlmacenesStockCentral
{
    public int Id { get; set; }

    public DateTime? Fecha { get; set; }

    public string? NºDeProducto { get; set; }

    public double? Litros { get; set; }
}
