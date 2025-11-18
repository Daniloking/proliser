using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class FacturacionDePintada
{
    public DateTime? FasFecha { get; set; }

    public double? FasBitotallImpresion { get; set; }

    public string? FasSerie { get; set; }

    public string? CliNombreFiscal { get; set; }

    public string? FasNumero { get; set; }

    public string? CliCodigo { get; set; }

    public int? FasCfSer { get; set; }

    public int? FasCfMan { get; set; }
}
