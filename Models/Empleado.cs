using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class Empleado
{
    public string? Codigo { get; set; }

    public string? Empleado1 { get; set; }

    public DateTime? EmFecBaja { get; set; }

    public int? EmRellenaParte { get; set; }

    public string? DepCodigo { get; set; }

    public int EmClave { get; set; }
}
