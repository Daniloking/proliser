using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessServicio
{
    public int NºServicio { get; set; }

    public double? Mant { get; set; }

    public string? NºDeCliente { get; set; }

    public string? Propietario { get; set; }

    public string? Via { get; set; }

    public string? DireccionDeServicio { get; set; }

    public string? Localidad { get; set; }

    public string? CodigoPostal { get; set; }

    public DateTime? Fecha { get; set; }

    public bool Limpieza { get; set; }

    public string? Proteccion { get; set; }

    public bool Pintura { get; set; }

    public decimal? PrecioSinIva { get; set; }

    public string? OrigenDeLlamada { get; set; }

    public string? Comercial { get; set; }

    public double? Comision { get; set; }

    public string? Operarios1 { get; set; }

    public string? Operarios2 { get; set; }

    public string? Operarios3 { get; set; }

    public string? Observaciones { get; set; }

    public string? NºDeFactura { get; set; }

    public decimal? BaseComisión { get; set; }

    public decimal? TrbSubcon { get; set; }

    public DateTime? FechaInicial { get; set; }

    public DateTime? FechaFinal { get; set; }

    public decimal? CuotaMes { get; set; }

    public string? TipoContrato { get; set; }

    public string? Facturacion { get; set; }

    public int? NPresupuesto { get; set; }

    public string? Control { get; set; }
}
