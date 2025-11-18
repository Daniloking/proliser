using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartesPmservicio
{
    public int PpmsId { get; set; }

    public int PpmsCfPpm { get; set; }

    public int PpmsCfServicio { get; set; }

    public int PpmsCfMantenimiento { get; set; }

    public int? PpmsTipo { get; set; }

    public string? PpmsHnormal { get; set; }

    public string? PpmsHextra { get; set; }

    public string? Cliente { get; set; }

    public string? DireccionObra { get; set; }

    public string? LocalidadObra { get; set; }

    public string? NumeroObra { get; set; }

    public string? Tipo { get; set; }

    public string? TotalHn { get; set; }

    public string? TotalHe { get; set; }

    public int? ImpCodPropietario { get; set; }

    public virtual TMantenimiento PpmsCfMantenimientoNavigation { get; set; } = null!;

    public virtual TServicio PpmsCfServicioNavigation { get; set; } = null!;
}
