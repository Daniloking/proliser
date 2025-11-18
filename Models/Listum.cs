using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class Listum
{
    public string Tipo { get; set; } = null!;

    public int Num { get; set; }

    public string? Cliente { get; set; }

    public DateTime? FechaAlta { get; set; }

    public string? Direccion { get; set; }

    public string? Numero { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public int? Estado { get; set; }

    public string? Aplicacion { get; set; }
}
