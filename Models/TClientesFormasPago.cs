using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TClientesFormasPago
{
    public int CfpClave { get; set; }

    public string? CfpCodigo { get; set; }

    public string? CfpTipoPago { get; set; }

    public string? CfpBanco { get; set; }

    public string? CfpProliser { get; set; }

    public string? CfpDirBanco { get; set; }

    public string? CfpCpbanco { get; set; }

    public string? CfpMunicipioBanco { get; set; }

    public string? CfpCc { get; set; }

    public string? CfpDcbanco { get; set; }

    public string? CfpObservaciones { get; set; }

    public int? CfpDiasVencimiento { get; set; }

    public bool? CfpTieneVencimiento { get; set; }

    public int? CfpDiasVtoEntrega { get; set; }

    public int? CfpNumDocumentos { get; set; }

    public int? CfpDiasPrimerVto { get; set; }

    public int? CfpDiasEntreVtos { get; set; }

    public string? CfpFpelectronico { get; set; }

    public virtual ICollection<TCliente> TClientes { get; set; } = new List<TCliente>();

    public virtual ICollection<TPresupuesto> TPresupuestos { get; set; } = new List<TPresupuesto>();
}
