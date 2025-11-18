using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ObrasCostesFactHora
{
    public string Tipo { get; set; } = null!;

    public int Num { get; set; }

    public string AbiertoCerrado { get; set; } = null!;

    public string Propietario { get; set; } = null!;

    public string Cliente { get; set; } = null!;

    public string Todo { get; set; } = null!;

    public string UltFra { get; set; } = null!;

    public decimal? HorasNoFact { get; set; }
}
