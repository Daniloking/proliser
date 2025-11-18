using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TEventosHistorial
{
    public int EvhClave { get; set; }

    public int? EvhTipoEvento { get; set; }

    public string? EvhTipoLlamada { get; set; }

    public DateTime? EvhFechaAlta { get; set; }

    public int? EvhCfEmfrom { get; set; }

    public string? EvhTexto { get; set; }

    public DateTime? EvhFechaDesde { get; set; }

    public DateTime? EvhFechaHasta { get; set; }

    public int? EvhPrioridad { get; set; }

    public int? EvhCfEmto { get; set; }

    public string? EvhNombre { get; set; }

    public string? EvhTlf1 { get; set; }

    public string? EvhTlf2 { get; set; }

    public string? EvhMovil { get; set; }

    public string? EvhContacto { get; set; }

    public int? EvhRealizado { get; set; }

    public bool? EvhLeido { get; set; }

    public string? EvhEmail { get; set; }

    public string? ImpNombrefrom { get; set; }

    public string? ImpCodpara { get; set; }

    public int? ImpId { get; set; }

    public int? EvhCfPre { get; set; }

    public int? EvhCfCli { get; set; }
}
