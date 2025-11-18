using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TCostesGastosDepartamento
{
    public int CgdClave { get; set; }

    public int? CgdCfDep { get; set; }

    public double? CgdPorcentaje { get; set; }

    public DateTime? CgdFechaInicio { get; set; }

    public DateTime? CgdFechaFin { get; set; }
}
