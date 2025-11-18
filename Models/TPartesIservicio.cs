using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartesIservicio
{
    public int PisId { get; set; }

    public int? PisCfParte { get; set; }

    public int? PisCfServicio { get; set; }

    public int? PisCfMantenimiento { get; set; }

    public string? PisHorasNormales1 { get; set; }

    public string? PisHorasExtras1 { get; set; }

    public string? PisHorasNormales2 { get; set; }

    public string? PisHorasExtras2 { get; set; }

    public string? PisHorasNormales3 { get; set; }

    public string? PisHorasExtras3 { get; set; }

    public string? PisHorasNormales4 { get; set; }

    public string? PisHorasExtras4 { get; set; }

    public string? PisHorasNormales5 { get; set; }

    public string? PisHorasExtras5 { get; set; }

    public string? PisHorasNormales6 { get; set; }

    public string? PisHorasExtras6 { get; set; }

    public string? PisHorasNormales7 { get; set; }

    public string? PisHorasExtras7 { get; set; }

    public string? Cliente { get; set; }

    public string? DireccionObra { get; set; }

    public string? LocalidadObra { get; set; }

    public string? NumeroObra { get; set; }

    public string? Tipo { get; set; }

    public string? TotalHn { get; set; }

    public string? TotalHe { get; set; }

    public virtual TMantenimiento? PisCfMantenimientoNavigation { get; set; }

    public virtual TPartesIndividuale? PisCfParteNavigation { get; set; }

    public virtual TServicio? PisCfServicioNavigation { get; set; }
}
