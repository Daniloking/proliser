using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPresupuestosLpartida
{
    public int ProClave { get; set; }

    public int? ProCfCap { get; set; }

    public int? ProCfAct { get; set; }

    public int? ProCfDep { get; set; }

    public string? ProCodigo { get; set; }

    public string? ProTitulo { get; set; }

    public double? ProMetros { get; set; }

    public int? ProTipoUnidad { get; set; }

    public double? ProPrecioUd { get; set; }

    public int? ProCfPrv { get; set; }

    public bool? ProEstado { get; set; }

    public double? ProPrecioSub { get; set; }

    public DateTime? ProFechaPetSub { get; set; }

    public string? ProComentarios { get; set; }

    public int? CodNumeroPresupuesto { get; set; }

    public string? Concepto { get; set; }

    public virtual TPresupuestosCapitulo? ProCfCapNavigation { get; set; }
}
