using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TCombinacion
{
    public int Id { get; set; }

    public string? NombreSubcontrata { get; set; }

    public string? Prov { get; set; }

    public string? Cif { get; set; }

    public string? Tipo { get; set; }

    public string? DomicilioFiscal { get; set; }

    public string? FormaPago { get; set; }

    public string? Servicio { get; set; }

    public string? DireccionObra { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string? Penalizacion { get; set; }

    public string? Apoderado { get; set; }

    public string? Dni { get; set; }

    public DateTime? FechaPoder { get; set; }

    public string? CiudadNotario { get; set; }

    public string? Retencion { get; set; }

    public DateTime? FechaContrato { get; set; }

    public string? NombreFirma { get; set; }

    public string? Dni2 { get; set; }

    public string? FormatoEnvio { get; set; }

    public string? DireccionEnvio { get; set; }

    public double? Importe { get; set; }

    public string? AppPresto { get; set; }

    public int? Contrato { get; set; }
}
