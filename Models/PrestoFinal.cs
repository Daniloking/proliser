using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class PrestoFinal
{
    public int PreClave { get; set; }

    public string? Codigo { get; set; }

    public string? Dep { get; set; }

    public string? Titulo { get; set; }

    public string? Comentarios { get; set; }

    public double? Metros { get; set; }

    public string? TipoUnidad { get; set; }

    public string? PrecioUd { get; set; }
}
