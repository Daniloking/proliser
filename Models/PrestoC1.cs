using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class PrestoC1
{
    public int PreClave { get; set; }

    public string? Codigo { get; set; }

    public string Dep { get; set; } = null!;

    public string? Titulo { get; set; }

    public string Comentarios { get; set; } = null!;

    public int Metros { get; set; }

    public string TipoUnidad { get; set; } = null!;

    public string PrecioUd { get; set; } = null!;
}
