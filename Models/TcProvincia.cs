using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcProvincia
{
    public int PrClave { get; set; }

    public int? PrCfPa { get; set; }

    public string? PrNombre { get; set; }

    public string? PrMatricula { get; set; }

    public int? PrCodigoPostal { get; set; }
}
