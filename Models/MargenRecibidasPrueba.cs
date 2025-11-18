using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class MargenRecibidasPrueba
{
    public string? PrvNombre { get; set; }

    public int? NSerMan { get; set; }

    public string Tipo { get; set; } = null!;

    public double? FactPto { get; set; }

    public double? UdFact { get; set; }

    public int? Facturado { get; set; }
}
