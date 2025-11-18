using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AjustesUnionUltFraFrec
{
    public string? Numero { get; set; }

    public string? Cliente { get; set; }

    public int? Estado { get; set; }

    public string UltFra { get; set; } = null!;

    public int? Horas { get; set; }

    public int? Prod { get; set; }

    public double? Sub { get; set; }
}
