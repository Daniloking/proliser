using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessFechaFactura
{
    public string? Cliente { get; set; }

    public DateTime? FechaDePagoReal { get; set; }

    public int Id { get; set; }

    public decimal? Importe { get; set; }

    public string? Note { get; set; }

    public double? Numero { get; set; }

    public string? Observaciones { get; set; }

    public int? PersonId { get; set; }

    public bool Private { get; set; }

    public DateTime? Realizado { get; set; }

    public string? Telf2 { get; set; }

    public string? Tipo { get; set; }

    public string? Tlef3 { get; set; }

    public string? Tlf1 { get; set; }

    public DateTime? VtoEntrega { get; set; }

    public DateTime? VtoPago { get; set; }

    public int? ITipoFactura { get; set; }

    public int? IIva { get; set; }

    public int? IFormaPago { get; set; }
}
