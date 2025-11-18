using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProductosVentum
{
    public int PrvClave { get; set; }

    public int? PrvCfPrd { get; set; }

    public double? PrvPrecio { get; set; }

    public DateTime? PrvFechaInicio { get; set; }

    public DateTime? PrvFechaFin { get; set; }

    public virtual TProducto PrvClaveNavigation { get; set; } = null!;
}
