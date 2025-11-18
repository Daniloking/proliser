using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VwEmpleadosDptoTotalesHora
{
    public int EmpleadoId { get; set; }

    public string? Empleado { get; set; }

    public double? AgsHoras { get; set; }

    public double? AgsMin { get; set; }

    public double? RstHoras { get; set; }

    public double? RstMin { get; set; }

    public double? VerHoras { get; set; }

    public double? VerMin { get; set; }

    public double? VenHoras { get; set; }

    public double? VenMin { get; set; }
}
