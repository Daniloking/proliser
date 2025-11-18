using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessMantenimiento
{
    public int NºMantenimiento { get; set; }

    public double? NºServicio { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Importe { get; set; }

    public string? Operarios1 { get; set; }

    public string? Operarios2 { get; set; }

    public string? Operarios3 { get; set; }

    public string? Observaciones { get; set; }

    public string? NºDeFactura { get; set; }

    public string? DireccionDeServicio { get; set; }

    public string? Propietario { get; set; }

    public string? Tipo { get; set; }

    public string? Localidad { get; set; }

    public string? Comercial { get; set; }

    public string? NºCliente { get; set; }

    public string? RazonSocial { get; set; }

    public string? Telefono { get; set; }

    public string? PedidoPor { get; set; }

    public DateTime? FechaPeticion { get; set; }

    public string? CogidoPor { get; set; }

    public string? NPropietario { get; set; }
}
