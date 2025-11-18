using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AjustesPc
{
    public string? Num { get; set; }

    public DateTime Fecha { get; set; }

    public decimal? HorasAgs { get; set; }

    public decimal? HorasRst { get; set; }

    public decimal? HorasVer { get; set; }

    public decimal? Coste { get; set; }
}
