using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VwEmpleadosDptoTotalesHora1
{
    public int EmpleadoId { get; set; }

    public string? Empleado { get; set; }

    public double? AgsHoras { get; set; }

    public int? AgsMin { get; set; }

    public double? RstHoras { get; set; }

    public int? RstMin { get; set; }

    public double? VerHoras { get; set; }

    public int? VerMin { get; set; }

    public double? VenHoras { get; set; }

    public int? VenMin { get; set; }
}
