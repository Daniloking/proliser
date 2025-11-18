using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TActividadesPrecio
{
    public int ApClave { get; set; }

    public int? ApCfCli { get; set; }

    public int? ApCfAct { get; set; }

    public double? ApPrecio { get; set; }

    public DateTime? ApFechaInicio { get; set; }

    public DateTime? ApFechaFin { get; set; }
}
