using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosImportes2
{
    public decimal? FarNjustificante { get; set; }

    public string? Direccion { get; set; }

    public int? Trabajo { get; set; }

    public string Tipo { get; set; } = null!;

    public double? FrlBaseImponible { get; set; }

    public string? Dpto { get; set; }

    public decimal? Cuenta { get; set; }
}
