using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TCostesGastosGenerale
{
    public int CggClave { get; set; }

    public double? CggPorcentaje { get; set; }

    public DateTime? CggFechaInicio { get; set; }

    public DateTime? CggFechaFin { get; set; }
}
