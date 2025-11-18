using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasRecibidasLinea
{
    public int FrlClave { get; set; }

    public int? FrlCfFar { get; set; }

    public string? FrlTitulo { get; set; }

    public string? FrlDescripcion { get; set; }

    public double? FrlUnidades { get; set; }

    public double? FrlPrecioUd { get; set; }

    public double? FrlBaseImponible { get; set; }

    public double? FrlImporte { get; set; }

    public string? FrlCfFri { get; set; }

    public int? FrlCfPar { get; set; }

    public int? FrlCfCg { get; set; }

    public int? FrlCfSer { get; set; }

    public int? FrlCfMan { get; set; }

    public int? FrlCfDep { get; set; }

    public string? ImpLetradepartamento { get; set; }

    public virtual TFacturasRecibida? FrlCfFarNavigation { get; set; }

    public virtual ICollection<ZTFacturasRecibidasLineasCoste> ZTFacturasRecibidasLineasCostes { get; set; } = new List<ZTFacturasRecibidasLineasCoste>();
}
