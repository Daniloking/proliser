using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TClientesContacto
{
    public int ClcClave { get; set; }

    public int? ClcCfCdr { get; set; }

    public string? ClcNombre { get; set; }

    public string? ClcApellidos { get; set; }

    public string? ClcTelefono { get; set; }

    public string? ClcTelefono2 { get; set; }

    public string? ClcMovil { get; set; }

    public string? ClcFax { get; set; }

    public string? ClcEmail { get; set; }

    public string? ClcCargo { get; set; }

    public bool? ClcComercial { get; set; }

    public bool? ClcFacturas { get; set; }

    public bool? ClcFiscal { get; set; }

    public bool? ClcFacturasPpal { get; set; }

    public bool? ClcCobros { get; set; }

    public string? ClcObservaciones { get; set; }

    public byte? ClcEnActivo { get; set; }

    public int? ClcQuiereFactura { get; set; }

    public int? ClcQuiereFotos { get; set; }

    public int? ImpClaveAnterior { get; set; }

    public string? ImpNombreApellidos { get; set; }

    public int? ImpIdContacto { get; set; }

    public bool? Noquieremailing { get; set; }

    public string? ClcDocumentacion { get; set; }

    public string? ClcEtiqueta { get; set; }

    public virtual TClientesDireccione? ClcCfCdrNavigation { get; set; }
}
