using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AjustesFactAnticipadum
{
    public string? Numero { get; set; }

    public string? Cliente { get; set; }

    public int? Estado { get; set; }

    public DateTime? UltFra { get; set; }

    public int? Ags { get; set; }

    public int? Rst { get; set; }

    public int? Ver { get; set; }

    public double? Biags { get; set; }

    public double? Birst { get; set; }

    public double? Biver { get; set; }
}
