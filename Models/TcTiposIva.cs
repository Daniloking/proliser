using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcTiposIva
{
    public int IvaClave { get; set; }

    public double? IvaPorcentaje { get; set; }

    public string? IvaDescripcion { get; set; }

    public bool? Activo { get; set; }

    public string? IdTipoImpuesto { get; set; }

    public virtual TcTiposImpuesto? IdTipoImpuestoNavigation { get; set; }

    public virtual ICollection<TFacturasServicio> TFacturasServicios { get; set; } = new List<TFacturasServicio>();
}
