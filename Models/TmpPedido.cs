using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpPedido
{
    public int? EmpleadoId { get; set; }

    public int? ClaveProveedor { get; set; }

    public string? Proveedor { get; set; }

    public int? ClaveProducto { get; set; }

    public string? Producto { get; set; }

    public double? CantidadGastada { get; set; }

    public double? Porcentaje { get; set; }

    public double? CantidadSolicitar { get; set; }

    public double? CantidadActual { get; set; }

    public double? CantidadFinal { get; set; }

    public double? ImporteTotal { get; set; }

    public double? CosteLitro { get; set; }
}
