using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TEvento
{
    public int EveClave { get; set; }

    public int? EveTipoEvento { get; set; }

    public string? EveTipoLlamada { get; set; }

    public DateTime? EveFechaAlta { get; set; }

    public int? EveCfEmfrom { get; set; }

    public string? EveTexto { get; set; }

    public DateTime? EveFechaDesde { get; set; }

    public DateTime? EveFechaHasta { get; set; }

    public int? EvePrioridad { get; set; }

    public int? EveCfEmto { get; set; }

    public string? EveNombre { get; set; }

    public string? EveTlf1 { get; set; }

    public string? EveTlf2 { get; set; }

    public string? EveMovil { get; set; }

    public string? EveContacto { get; set; }

    public int? EveRealizado { get; set; }

    public bool? EveLeido { get; set; }

    public string? EveEmail { get; set; }

    public bool? EveNuevo { get; set; }

    public string? ImpCodpara { get; set; }

    public string? ImpNombrefrom { get; set; }

    public int? ImpId { get; set; }

    public int? EveCfPre { get; set; }

    public int? EveCfCli { get; set; }
}
