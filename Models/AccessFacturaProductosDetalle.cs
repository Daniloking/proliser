using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessFacturaProductosDetalle
{
    public int NºPedido { get; set; }

    public string? Cliente { get; set; }

    public DateTime? Fecha { get; set; }

    public double? DtoProntoPago { get; set; }

    public decimal? Total { get; set; }

    public string? NFactura { get; set; }

    public double? Peso { get; set; }

    public string? Almacen { get; set; }

    public string? Actualizado { get; set; }
}
