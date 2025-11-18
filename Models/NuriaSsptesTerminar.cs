using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class NuriaSsptesTerminar
{
    public int Servicio { get; set; }

    public int Mantenimiento { get; set; }

    public int? Presupuesto { get; set; }

    public string? Cliente { get; set; }

    public string? PreLocal { get; set; }

    public DateTime? FechaAlta { get; set; }

    public string? Direccion { get; set; }

    public string? Numero { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }
}
