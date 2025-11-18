using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AjustesUnionUltFacPc
{
    public string? Numero { get; set; }

    public string? Cliente { get; set; }

    public int? Estado { get; set; }

    public DateTime? UltFra { get; set; }

    public decimal? Horas { get; set; }

    public decimal? HorasAgs { get; set; }

    public decimal? HorasRst { get; set; }

    public decimal? HorasVer { get; set; }
}
