using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VistaUnionServMan
{
    public string Tipo { get; set; } = null!;

    public int Servicio { get; set; }

    public int Mantenimiento { get; set; }

    public int? Presupuesto { get; set; }

    public string? Cliente { get; set; }

    public DateTime? FechaAlta { get; set; }

    public string? Direccion { get; set; }

    public string? Numero { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public string? TipoMantenimiento { get; set; }

    public int? Estado { get; set; }

    public string? Departamento { get; set; }
}
