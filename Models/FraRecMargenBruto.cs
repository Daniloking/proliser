using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class FraRecMargenBruto
{
    public string? PrvNombre { get; set; }

    public string? Codigo { get; set; }

    public double? BaseImponible { get; set; }

    public string Tipo { get; set; } = null!;

    public int? Sm { get; set; }

    public int? Estado { get; set; }

    public DateTime? FarFecha { get; set; }

    public string? Codapp { get; set; }
}
