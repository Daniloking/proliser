using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AjustesUnionUltFraProd
{
    public string? Numero { get; set; }

    public string? Cliente { get; set; }

    public int? Estado { get; set; }

    public string UltFra { get; set; } = null!;

    public int? Horas { get; set; }

    public double? Prod { get; set; }
}
