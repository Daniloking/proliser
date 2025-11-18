using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TControlAlmacen
{
    public int CalClave { get; set; }

    public int? CalCfAl { get; set; }

    public int? CalCfPrd { get; set; }

    public double? CalCantidad { get; set; }

    public DateTime? CalFecha { get; set; }

    public int? CalTipo { get; set; }

    public virtual TAlmacene? CalCfAlNavigation { get; set; }

    public virtual TProducto? CalCfPrdNavigation { get; set; }
}
