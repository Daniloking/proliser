using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcActividade
{
    public int ActClave { get; set; }

    public string? ActGrupo { get; set; }

    public string? ActSubgrupo { get; set; }

    public string? ActTipo { get; set; }

    public string? ActDescripcion { get; set; }

    public string? ActDescripcionCatalan { get; set; }

    public double? ActCfDep { get; set; }

    public bool? ActEstado { get; set; }

    public int? TcActividadesGrupoClave { get; set; }

    public int? TcActividadesSubgrupoClave { get; set; }

    public string? ImpDescripcioncorta { get; set; }
}
