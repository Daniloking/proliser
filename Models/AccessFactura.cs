using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessFactura
{
    public string? NºDeFactura { get; set; }

    public string? NºDeCliente { get; set; }

    public string? FormaDePago { get; set; }

    public DateTime? FechaDeVencimiento { get; set; }

    public DateTime? FechaFactura { get; set; }

    public string? Texto { get; set; }

    public string? RazonSocial { get; set; }

    public string? PrContacto { get; set; }

    public string? DomicilioSocial { get; set; }

    public string? Localidad { get; set; }

    public string? CPostal { get; set; }

    public string? RazonSocial1 { get; set; }

    public string? DomicilioSocial1 { get; set; }

    public string? CodigoPostal1 { get; set; }

    public string? Localidad1 { get; set; }

    public string? Cif1 { get; set; }

    public string? Telefono { get; set; }

    public double? Iva { get; set; }

    public decimal? BaseImponible { get; set; }

    public string? A { get; set; }

    public string? B { get; set; }

    public string? C { get; set; }

    public string? D { get; set; }

    public string? E { get; set; }

    public string? F { get; set; }

    public string? G { get; set; }

    public string? H { get; set; }

    public string? DireccionDeServicio { get; set; }

    public double? NºDeServicio { get; set; }

    public double? PorcentajeRetencion { get; set; }

    public double? NMante { get; set; }

    public string? Ref { get; set; }

    public double? TotalLimpieza { get; set; }

    public double? TotalRestauracion { get; set; }

    public int? IDireccion { get; set; }

    public int? IContacto { get; set; }
}
