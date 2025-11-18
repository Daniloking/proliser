using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TEpi
{
    public int EpiClave { get; set; }

    public string? EpiCodigo { get; set; }

    public string? EpiNombre { get; set; }

    public string? EpiDescripcion { get; set; }

    public int? EpiTipo { get; set; }

    public int? EpiStockMin { get; set; }

    public int? EpiOrigen { get; set; }

    public double? EpiCoste { get; set; }
}
