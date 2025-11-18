using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosMargenFacrec
{
    public string? PrvNombre { get; set; }

    public int? NSerMan { get; set; }

    public string Tipo { get; set; } = null!;

    public double? Totalrec { get; set; }
}
