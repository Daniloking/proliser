using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessPresupuestosPartida
{
    public double? NPresu { get; set; }

    public string? Concepto { get; set; }

    public string? Comentario { get; set; }

    public int? IdConcepto { get; set; }
}
