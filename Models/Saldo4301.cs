using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class Saldo4301
{
    public int FasClave { get; set; }

    public string? FasSerie { get; set; }

    public string? FasNumero { get; set; }

    public DateTime? FasFecha { get; set; }

    public DateTime? FasFecEntregaReal { get; set; }

    public DateTime? FasFecVtoReal { get; set; }

    public DateTime? FasFecEntregaTeorica { get; set; }

    public DateTime? FasFecVtoTeorica { get; set; }

    public double? FasTotalFinalImpresion { get; set; }

    public string? CliCodigo { get; set; }

    public string? CliNombreFiscal { get; set; }
}
