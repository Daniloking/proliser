using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcActividadesPrecio
{
    public int PrcClave { get; set; }

    public int? ActClave { get; set; }

    public string? PrcPrecio { get; set; }

    public DateTime? PrcFechaIni { get; set; }

    public DateTime? PrcFechaFin { get; set; }
}
