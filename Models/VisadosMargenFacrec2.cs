using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosMargenFacrec2
{
    public string? PrvNombre { get; set; }

    public int? NSerMan { get; set; }

    public string Tipo { get; set; } = null!;

    public double? Totalrec { get; set; }
}
