using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpComprasVentasInf
{
    public string? Usuario { get; set; }

    public string? Codigoproducto { get; set; }

    public string? Nombreproducto { get; set; }

    public double? Ventaslitros { get; set; }

    public double? Ventasimporte { get; set; }

    public double? Compraslitros { get; set; }

    public double? Comprasimporte { get; set; }
}
