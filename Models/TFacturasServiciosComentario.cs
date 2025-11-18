using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasServiciosComentario
{
    public int FascClave { get; set; }

    public int? FascCfFas { get; set; }

    public int? FascCfFap { get; set; }

    public string? FascComentario { get; set; }

    public DateTime? FascFecha { get; set; }

    public int? FascCfEm { get; set; }

    public DateTime? FascFechaUltima { get; set; }

    public DateTime? FascFechaProxima { get; set; }

    public string? ImpEmpleadonombre { get; set; }

    public string? ImpEmpleadoclave { get; set; }

    public virtual TFacturasServicio FascClaveNavigation { get; set; } = null!;
}
