using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ViewControlSerMan
{
    public string Tipo { get; set; } = null!;

    public int Servicio { get; set; }

    public int Mantenimiento { get; set; }

    public int? Presupuesto { get; set; }

    public string? Cliente { get; set; }

    public string? Propietario { get; set; }

    public string? Calle { get; set; }

    public string? Numero { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public DateTime? FechaAlta { get; set; }

    public DateTime? FechaFin { get; set; }

    public double? PrecioPto { get; set; }

    public double? PrecioFact { get; set; }

    public string? Proveedor { get; set; }

    public double? Limpieza { get; set; }

    public double? Restauracion { get; set; }

    public double? Verticales { get; set; }

    public double? Subcontrata { get; set; }
}
