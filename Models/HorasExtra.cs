using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class HorasExtra
{
    public string? Codigo { get; set; }

    public string? Empleado { get; set; }

    public DateTime? Baja { get; set; }

    public int? Parte { get; set; }

    public string? Dep { get; set; }

    public int EmClave { get; set; }

    public string? Sm { get; set; }

    public decimal? Horas { get; set; }

    public DateTime? Fecha { get; set; }
}
