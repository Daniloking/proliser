using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProveedore
{
    public int PrvClave { get; set; }

    public int? PrvCfTip { get; set; }

    public string? PrvCodigo { get; set; }

    public string? PrvNombre { get; set; }

    public string? PrvNifcif { get; set; }

    public string? PrvBanco { get; set; }

    public string? PrvSucursal { get; set; }

    public string? PrvDc { get; set; }

    public string? PrvCuenta { get; set; }

    public string? PrvIban { get; set; }

    public int? PrvCfPfp { get; set; }

    public int? PrvCfCg { get; set; }

    public string? PrvWeb { get; set; }

    public bool? PrvInfArchivada { get; set; }

    public string? PrvProductoServicio { get; set; }

    public string? PrvObservaciones { get; set; }

    public bool? PrvSubcontratado { get; set; }

    public string? PrvTipo2 { get; set; }

    public string? PrvTipoIva { get; set; }

    public string? CodProveedoresAntiguo { get; set; }

    public string? PrvTipoImpuestoId { get; set; }

    public double? PrvRetencionGarantia { get; set; }

    public int? PrvEstado { get; set; }

    public string PrvPais { get; set; } = null!;

    public string? PrvEmailSolicitudPto { get; set; }

    public string? PrvVisadoEjecucion { get; set; }

    public string? PrvVisadoPrevencion { get; set; }

    public string? PrvVisadoImporte { get; set; }

    public virtual ICollection<TProveedoresDireccione> TProveedoresDirecciones { get; set; } = new List<TProveedoresDireccione>();
}
