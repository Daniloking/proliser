using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosFactRecibida
{
    public int? Trabajo { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Dpto { get; set; }

    public double? Importe { get; set; }
}
