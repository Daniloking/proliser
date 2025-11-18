using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosJustificantes2
{
    public decimal? FarNjustificante { get; set; }

    public string? Direccion { get; set; }

    public int? Trabajo { get; set; }

    public string Tipo { get; set; } = null!;

    public decimal? Cuenta { get; set; }
}
