using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpCostesmostrarProducto
{
    public int EmpleadoId { get; set; }

    public int Num { get; set; }

    public string? Tipo { get; set; }

    public DateTime? Fecha { get; set; }

    public double? Importe { get; set; }

    public string? ClaveParte { get; set; }

    public string? Producto { get; set; }

    public double? Litros { get; set; }
}
