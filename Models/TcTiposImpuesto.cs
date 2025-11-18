using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcTiposImpuesto
{
    public string ImpuestoId { get; set; } = null!;

    public double? Iva { get; set; }

    public double? Irpf { get; set; }

    public string? Cuenta { get; set; }

    public bool? Activo { get; set; }

    public string? CuentaIva { get; set; }

    public string? GrupoIva { get; set; }

    public string? GrupoIrpf { get; set; }

    public string? ClaseIva { get; set; }

    public string? ClaseIrpf { get; set; }

    public string? Libro { get; set; }

    public string? SubClase { get; set; }

    public string? EmitidasRecibidas { get; set; }

    public string? AutoFactura { get; set; }

    public string? Descripcion { get; set; }

    public string? SubClaseIrpf { get; set; }

    public string? Comentario { get; set; }

    public string? ImpuestoElectronico { get; set; }

    public virtual ICollection<TcTiposIva> TcTiposIvas { get; set; } = new List<TcTiposIva>();
}
