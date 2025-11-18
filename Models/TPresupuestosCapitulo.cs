using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPresupuestosCapitulo
{
    public int CapClave { get; set; }

    public int? CapCfPre { get; set; }

    public string? CapCodigoText { get; set; }

    public string? CapDescripcion { get; set; }

    public string? CapComentarios { get; set; }

    public int? CapCodigo { get; set; }

    public virtual TPresupuesto? CapCfPreNavigation { get; set; }

    public virtual ICollection<TPresupuestosLpartida> TPresupuestosLpartida { get; set; } = new List<TPresupuestosLpartida>();
}
