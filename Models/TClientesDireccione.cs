using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TClientesDireccione
{
    public int CdrClave { get; set; }

    public int? CdrCfCli { get; set; }

    public bool? CdrPrincipal { get; set; }

    public int? CdrCfTv { get; set; }

    public string? CdrNombre { get; set; }

    public string? CdrNumero { get; set; }

    public string? CdrPiso { get; set; }

    public string? CdrLocalidad { get; set; }

    public int? CdrCfPr { get; set; }

    public string? CdrCp { get; set; }

    public string? CdrTelefono { get; set; }

    public string? CdrMovil { get; set; }

    public string? CdrFax { get; set; }

    public string? CdrObservaciones { get; set; }

    public string? CodClienteImportacion { get; set; }

    public string? TipoViaImportacion { get; set; }

    public string? NombreClienteImportacion { get; set; }

    public virtual ICollection<TClientesContacto> TClientesContactos { get; set; } = new List<TClientesContacto>();
}
