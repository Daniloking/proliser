using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class View1PruebaAjuste
{
    public string? Numero { get; set; }

    public string? Cliente { get; set; }

    public int? Estado { get; set; }

    public DateTime? UltFra { get; set; }

    public int Servicio { get; set; }

    public int Mantenimiento { get; set; }

    public decimal? CosteHoras { get; set; }
}
