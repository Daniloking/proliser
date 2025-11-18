using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosFactEmitida
{
    public string Tipo { get; set; } = null!;

    public int? NSerMan { get; set; }

    public double? Lmp { get; set; }

    public double? Rst { get; set; }

    public double? Ver { get; set; }

    public int? Estado { get; set; }

    public string? UltFra { get; set; }
}
