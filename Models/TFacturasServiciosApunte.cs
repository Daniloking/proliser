using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasServiciosApunte
{
    public int FasaClave { get; set; }

    public string? FasaCodigo { get; set; }

    public int? FasaCfFas { get; set; }

    public int? FasaCfFap { get; set; }

    public DateTime? FasaFecha { get; set; }

    public double? FasaImporte { get; set; }

    public string? FasaTipo { get; set; }

    public int? ImpIdAppts { get; set; }

    public string? ImpNfactura { get; set; }

    public DateTime? ImpFecharealentrega { get; set; }

    public DateTime? ImpFecharealvto { get; set; }

    public string? ImpOtro1 { get; set; }

    public string? ImpNfacturaP { get; set; }

    public virtual TFacturasServicio? FasaCfFasNavigation { get; set; }
}
