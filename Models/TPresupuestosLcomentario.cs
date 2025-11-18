using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPresupuestosLcomentario
{
    public int PrcClave { get; set; }

    public int? PrcCfPre { get; set; }

    public int? PrcCfEm { get; set; }

    public DateTime? PrcFecha { get; set; }

    public string? PrcComentario { get; set; }

    public DateTime? PrcFechaProximaLlamada { get; set; }

    public virtual TPresupuesto? PrcCfPreNavigation { get; set; }
}
