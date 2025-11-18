using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ServiciosMantenimiento
{
    public string Tipo { get; set; } = null!;

    public int Num { get; set; }

    public string? Cliente { get; set; }

    public string? Direccion { get; set; }

    public string? Numero { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public int? Estado { get; set; }

    public string? Todo { get; set; }

    public double? Limp { get; set; }

    public double? Rst { get; set; }

    public double? Ver { get; set; }

    public double? Importe { get; set; }
}
