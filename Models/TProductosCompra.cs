using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProductosCompra
{
    public int PrcClave { get; set; }

    public int? PrcCfPrd { get; set; }

    public double? PrcPrecio { get; set; }

    public DateTime? PrcFechaInicio { get; set; }

    public DateTime? PrcFechaFin { get; set; }

    public virtual TProducto PrcClaveNavigation { get; set; } = null!;

    public virtual ICollection<TFacturasRecibida> TFacturasRecibida { get; set; } = new List<TFacturasRecibida>();
}
