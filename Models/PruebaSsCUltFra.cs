using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class PruebaSsCUltFra
{
    public string Tipo { get; set; } = null!;

    public int Num { get; set; }

    public string Est { get; set; } = null!;

    public string? Cliente { get; set; }
}
