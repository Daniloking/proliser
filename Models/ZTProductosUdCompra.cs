using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ZTProductosUdCompra
{
    public int PruClave { get; set; }

    public int? PruCfPrd { get; set; }

    public DateTime? PruFecha { get; set; }

    public int? PruCantidad { get; set; }

    public decimal? PruPrecio { get; set; }

    public string? PruObservaciones { get; set; }

    public virtual TProducto? PruCfPrdNavigation { get; set; }
}
