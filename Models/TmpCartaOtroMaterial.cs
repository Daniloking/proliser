using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpCartaOtroMaterial
{
    public int IdTmpCartaOtroMaterial { get; set; }

    public string? CodigoEmpleado { get; set; }

    public int? ClaveEmpleado { get; set; }

    public string? NombreEmpleado { get; set; }

    public string? ApellidosEmpleado { get; set; }

    public string? DescripcionMaterial { get; set; }

    public string? MotivoEntrega { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public string? Usuario { get; set; }

    public double? Valor { get; set; }
}
