using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ObrasAbiertasCostesNoFact
{
    public string Tipo { get; set; } = null!;

    public int Num { get; set; }

    public string AbiertoCerrado { get; set; } = null!;

    public string? Propietario { get; set; }

    public string? Cliente { get; set; }

    public string? Todo { get; set; }

    public DateTime? UltFra { get; set; }

    public decimal? HorasNoFact { get; set; }

    public double? ProductoNoFact { get; set; }

    public double? SubNoFact { get; set; }
}
