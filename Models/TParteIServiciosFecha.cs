using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TParteIServiciosFecha
{
    public int PisfId { get; set; }

    public int? PisfCfPis { get; set; }

    public int? PisfCfParte { get; set; }

    public int? PisfCfEmpleado { get; set; }

    public int? PisfCfServicio { get; set; }

    public int? PisfCfMantenimiento { get; set; }

    public DateTime? PisfFecha { get; set; }

    public string? PisfHorasNormales { get; set; }

    public string? PisfHorasExtra { get; set; }
}
