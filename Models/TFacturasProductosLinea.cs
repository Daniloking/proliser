using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasProductosLinea
{
    public int FplClave { get; set; }

    public int? FplCfFap { get; set; }

    public string? FplTitulo { get; set; }

    public string? FplDescripcion { get; set; }

    public double? FplUnidades { get; set; }

    public double? FplPrecioUd { get; set; }

    public double? FplBaseImponible { get; set; }

    public double? FplImporte { get; set; }

    public int? FplCfFpi { get; set; }

    public int? FplCfCi { get; set; }

    public int? FplCfPrd { get; set; }

    public double? FplDescuento { get; set; }

    public decimal? ImpNpedido { get; set; }

    public string? ImpProductocodigo { get; set; }

    public virtual TFacturasProducto? FplCfFapNavigation { get; set; }

    public virtual TProducto? FplCfPrdNavigation { get; set; }
}
