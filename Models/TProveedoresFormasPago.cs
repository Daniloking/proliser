using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProveedoresFormasPago
{
    public int PfpClave { get; set; }

    public string? PfpCodigo { get; set; }

    public string? PfpDescripcion { get; set; }

    public string? PfpVencimiento { get; set; }

    public int? PfpDiasVencimiento { get; set; }
}
