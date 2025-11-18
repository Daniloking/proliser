using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AjustesPi
{
    public string? Num { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Coste { get; set; }

    public int? EmCfDep { get; set; }

    public decimal? HorasAgs { get; set; }

    public decimal? HorasRst { get; set; }

    public decimal? HorasVer { get; set; }
}
