using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessFacturasRecibida
{
    public double? NºServicio { get; set; }

    public double? NºMantenimiento { get; set; }

    public decimal? Importe { get; set; }

    public string? Proveedor { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Descripcion { get; set; }

    public string? Actualizado { get; set; }

    public string? Tipo { get; set; }

    public string? CuentaContable { get; set; }

    public int? IProveedor { get; set; }

    public int? ICuentaGasto { get; set; }

    public int? ICodigoProv { get; set; }

    public string? StrNombreProv { get; set; }
}
