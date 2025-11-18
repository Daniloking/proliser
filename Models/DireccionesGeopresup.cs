using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class DireccionesGeopresup
{
    public string Tipo { get; set; } = null!;

    public int Numero { get; set; }

    public string? Direccion { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Cliente { get; set; }
}
