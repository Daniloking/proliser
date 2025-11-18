using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VFacturasServicio
{
    public int CliClave { get; set; }

    public string? CliCodigo { get; set; }

    public string? CliNombreFiscal { get; set; }

    public int FasClave { get; set; }

    public string? FasSerie { get; set; }

    public string? FasNumero { get; set; }

    public int? FasCfSer { get; set; }

    public int? FasCfMan { get; set; }
}
