using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpStockProducto
{
    public int Id { get; set; }

    public int? IdProducto { get; set; }

    public int? IdAlmacen { get; set; }

    public string? CodigoProducto { get; set; }

    public string? NombreProducto { get; set; }

    public string? NombreAlmacen { get; set; }

    public int? Cantidad { get; set; }

    public int? StockMinimo { get; set; }

    public double? PrecioUnitario { get; set; }

    public double? CosteTotal { get; set; }

    public string? Usuario { get; set; }
}
