using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasServiciosHijo
{
    public int FshClave { get; set; }

    public int? FshCfSerpadre { get; set; }

    public int? FshCfSer { get; set; }

    public int? FshCfFas { get; set; }

    public string? FshDireccion { get; set; }

    public string? FshLocalidad { get; set; }

    public DateTime? FshFechaInicio { get; set; }

    public DateTime? FshFechaFin { get; set; }

    public double? FshNumMeses { get; set; }

    public double? FshImporte { get; set; }

    public int? FshIva { get; set; }

    public string? FshMiRef { get; set; }
}
