using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartesIndividuale
{
    public int PiId { get; set; }

    public int? PiCfEmpleado { get; set; }

    public DateTime? PiFecha { get; set; }

    public int? PiTotalHoras { get; set; }

    public int? PiTotalMinutos { get; set; }

    public int? PiTotalHoraExtra { get; set; }

    public int? PiTotalMinutosExtras { get; set; }

    public string? PiObservaciones { get; set; }

    public DateTime? PiFechaDesde { get; set; }

    public DateTime? PiFechaHasta { get; set; }

    public string? PiTotalHorasNormales { get; set; }

    public string? PiTotalHorasExtras { get; set; }

    public virtual TEmpleado? PiCfEmpleadoNavigation { get; set; }

    public virtual ICollection<TPartesIservicio> TPartesIservicios { get; set; } = new List<TPartesIservicio>();
}
