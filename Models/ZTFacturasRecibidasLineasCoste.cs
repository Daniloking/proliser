using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ZTFacturasRecibidasLineasCoste
{
    public int FrlcClave { get; set; }

    public int? FrlcCfFrl { get; set; }

    public double? FrlcUnidad { get; set; }

    public int? FrlcCfDep { get; set; }

    public int? FrlcTipo { get; set; }

    public virtual TFacturasRecibidasLinea? FrlcCfFrlNavigation { get; set; }
}
