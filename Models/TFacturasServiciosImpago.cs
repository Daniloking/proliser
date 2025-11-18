using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasServiciosImpago
{
    public int FasiClave { get; set; }

    public int? FasiCfFas { get; set; }

    public int? FasiCfFap { get; set; }

    public DateTime? FasiFechaDesde { get; set; }

    public DateTime? FasiFechaHasta { get; set; }

    public int? FasiCfFsa { get; set; }

    public string? FasiTipo { get; set; }

    public int? ImpIdAppts { get; set; }

    public double? ImpImporte { get; set; }

    public string? ImpNfactura { get; set; }

    public DateTime? ImpFecharealentrega { get; set; }

    public DateTime? ImpFecharealvto { get; set; }

    public string? ImpOtro1 { get; set; }

    public string? ImpNfacturap { get; set; }

    public virtual TFacturasServicio FasiClaveNavigation { get; set; } = null!;
}
