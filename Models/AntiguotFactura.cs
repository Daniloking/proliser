using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AntiguotFactura
{
    public int FacClave { get; set; }

    public string? FacSerie { get; set; }

    public int? FacNumero { get; set; }

    public string? FacNumCompleto { get; set; }

    public int? FacCfSer { get; set; }

    public int? FacCfMan { get; set; }

    public int? FacCfCli { get; set; }

    public int? FacCfCdr { get; set; }

    public int? FacCfClc { get; set; }

    public DateTime? FacFecha { get; set; }

    public DateTime? FacFecEntregaReal { get; set; }

    public DateTime? FacFecVtoReal { get; set; }

    public DateTime? FacFecRetencion { get; set; }

    public string? FacReferencia { get; set; }

    public string? FacMiReferencia { get; set; }

    public decimal? FacBaseImponible { get; set; }

    public double? FacRetencion { get; set; }

    public int? FacCfIva { get; set; }

    public bool? FacEsAorigen { get; set; }

    public bool? FacEnContabilidad { get; set; }

    public bool? FacPagada { get; set; }

    public int? FacCfCfp { get; set; }
}
