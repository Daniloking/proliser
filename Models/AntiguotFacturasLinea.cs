using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AntiguotFacturasLinea
{
    public int FalClave { get; set; }

    public int? FalCfFac { get; set; }

    public int? FalCfPar { get; set; }

    public string? FalTitulo { get; set; }

    public double? FalUnidades { get; set; }

    public decimal? FalPrecioUd { get; set; }

    public int? FalSigno { get; set; }
}
