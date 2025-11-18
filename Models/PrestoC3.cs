using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class PrestoC3
{
    public int PreClave { get; set; }

    public string? Codigo { get; set; }

    public string? Dep { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Comentarios { get; set; }

    public string Metros { get; set; } = null!;

    public string TipoUnidad { get; set; } = null!;

    public string PrecioUd { get; set; } = null!;
}
