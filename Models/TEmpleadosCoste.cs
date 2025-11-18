using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TEmpleadosCoste
{
    public int EmcClave { get; set; }

    public int? EmcCfEm { get; set; }

    public decimal? EmcHoraNormal { get; set; }

    public decimal? EmcHoraExtra { get; set; }

    public DateTime? EmcFechaInicio { get; set; }

    public DateTime? EmcFechaFin { get; set; }

    public virtual TEmpleado? EmcCfEmNavigation { get; set; }
}
