using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpCalendarioInforme
{
    public int InfcalendarioId { get; set; }

    public string? Cliente { get; set; }

    public string? CodigoCliente { get; set; }

    public string? NumFactura { get; set; }

    public DateTime? FechaFactura { get; set; }

    public DateTime? FechaUltimaLlamada { get; set; }

    public DateTime? FechaProximaLlamada { get; set; }

    public int? NumMeses { get; set; }

    public double? ImportePagar { get; set; }

    public double? ImporteRetencion { get; set; }

    public double? Limpieza { get; set; }

    public double? Restauracion { get; set; }

    public double? Metro { get; set; }

    public double? Vertical { get; set; }

    public int? Servicio { get; set; }

    public int? Mantenimiento { get; set; }

    public double? BaseImponible { get; set; }

    public double? Comision { get; set; }

    public string? Comercial { get; set; }

    public string? Direccion { get; set; }

    public string? NumeroDir { get; set; }

    public double? ImporteFactura { get; set; }

    public string? NombreContacto { get; set; }

    public string? TfnoContacto { get; set; }

    public string? Tipo { get; set; }

    public DateTime? FechaApunte { get; set; }

    public string? Usuario { get; set; }

    public int? FasClave { get; set; }

    public string? Localidad { get; set; }

    public string? CodFormaPago { get; set; }

    public DateTime? FechaVtoTeorica { get; set; }
}
