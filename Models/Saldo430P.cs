using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class Saldo430P
{
    public int FapClave { get; set; }

    public string? FapSerie { get; set; }

    public string? FapNumero { get; set; }

    public DateTime? FapFecha { get; set; }

    public string? CliCodigo { get; set; }

    public string? CliNombreFiscal { get; set; }

    public DateTime? FapFecEntregaReal { get; set; }

    public double? FapImporte { get; set; }
}
