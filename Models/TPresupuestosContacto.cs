using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPresupuestosContacto
{
    public int PrccClave { get; set; }

    public int? PrccCfPre { get; set; }

    public int? PrccCfClc { get; set; }

    public string? PrccContacto { get; set; }

    public string? PrccTlf1 { get; set; }

    public string? PrccTlf2 { get; set; }

    public string? PrccMovil { get; set; }

    public string? PrccFax { get; set; }

    public string? PrccEmail { get; set; }

    public string? PrccComentarios { get; set; }

    public bool? PrccInicial { get; set; }

    public virtual TPresupuesto? PrccCfPreNavigation { get; set; }
}
