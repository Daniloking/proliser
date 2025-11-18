using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TContratosSql
{
    public int Id { get; set; }

    public string? Numero { get; set; }

    public string? Anexo { get; set; }

    public DateTime? FechaContrato { get; set; }

    public string? Empresa { get; set; }

    public string? Obra { get; set; }

    public string? DocumentoContrato { get; set; }

    public string? Contacto { get; set; }

    public string? Presupuesto { get; set; }

    public string? Tipo { get; set; }

    public double? Importe { get; set; }

    public string? TipoTrabajo { get; set; }

    public string? Retencion { get; set; }

    public string? ClausulaRetencion { get; set; }

    public DateTime? FechaEnvioDocumentacion { get; set; }

    public string? DocumentacionEnviadoPor { get; set; }

    public string? FormatoEnvioDocumentacion { get; set; }

    public string? DireccionEnvioDocumentacion { get; set; }

    public DateTime? FechaFirmaProliser { get; set; }

    public DateTime? FechaFirmaCliente { get; set; }

    public DateTime? FechaEnvioAcliente { get; set; }

    public string? ContratoEnviadoPor { get; set; }

    public string? FormatoEnvioContrato { get; set; }

    public string? DireccionEnvioContrato { get; set; }

    public DateTime? FechaRecepcionOriginal { get; set; }

    public DateTime? Reclamacion { get; set; }

    public string? Servicio { get; set; }
}
