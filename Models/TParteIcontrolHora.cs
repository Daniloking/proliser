using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TParteIcontrolHora
{
    public int PisId { get; set; }

    public int? PisCfParte { get; set; }

    public int? PiCfEmpleado { get; set; }

    public DateTime? Fecha { get; set; }

    public string? TotalHn { get; set; }

    public string? TotalHe { get; set; }

    public virtual TEmpleado? PiCfEmpleadoNavigation { get; set; }
}
