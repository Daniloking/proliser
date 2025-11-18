using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class Presto
{
    public int PreClave { get; set; }

    public string? Codigo { get; set; }

    public string? CapDescripcion { get; set; }

    public string? ProCodigo { get; set; }

    public int? ProCfDep { get; set; }

    public string? ProTitulo { get; set; }

    public string? ProComentarios { get; set; }

    public double? ProMetros { get; set; }

    public int? ProTipoUnidad { get; set; }

    public double? ProPrecioUd { get; set; }
}
