using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ZTFacturasProductosImpuesto
{
    public int FpiClave { get; set; }

    public string? FpiCodigo { get; set; }

    public string? FpiDescripcion { get; set; }

    public decimal? FpiValor { get; set; }
}
