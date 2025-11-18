using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartesPmservicioProducto
{
    public int PpmspId { get; set; }

    public int PpmspCfPpm { get; set; }

    public int PpmspCfServicio { get; set; }

    public int PpmspCfMantenimiento { get; set; }

    public int PpmspCfProducto { get; set; }

    public double? PpmspCantidad { get; set; }

    public int? Indice { get; set; }

    public int? PpmsCfPpm { get; set; }

    public string? ImpCodigoProducto { get; set; }

    public virtual TMantenimiento PpmspCfMantenimientoNavigation { get; set; } = null!;

    public virtual TProducto PpmspCfProductoNavigation { get; set; } = null!;

    public virtual TServicio PpmspCfServicioNavigation { get; set; } = null!;
}
