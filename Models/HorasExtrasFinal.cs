using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class HorasExtrasFinal
{
    public string? Codigo { get; set; }

    public string? Empleado { get; set; }

    public DateTime? EmFecBaja { get; set; }

    public int? EmRellenaParte { get; set; }

    public string? DepCodigo { get; set; }

    public string? Expr1 { get; set; }

    public decimal? Horas { get; set; }

    public DateTime? Fecha { get; set; }
}
