using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class FactPendientesSoloRetencion
{
    public string? Serie { get; set; }

    public string? Factura { get; set; }

    public DateTime? FechaFra { get; set; }

    public string? Cliente { get; set; }

    public string? Direccion { get; set; }

    public double? ImporteFra { get; set; }

    public string Tipo { get; set; } = null!;

    public int? Trabajo { get; set; }

    public double? Retencion { get; set; }

    public double? ImporteRetencion { get; set; }

    public DateTime? RetencionPagada { get; set; }

    public DateTime? FechaApunte { get; set; }

    public double? ImporteApunte { get; set; }
}
