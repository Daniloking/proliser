using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ServiciosRp
{
    public int SerClave { get; set; }

    public int? SerCfPre { get; set; }

    public string? CliNombreFiscal { get; set; }

    public string? ProNombre { get; set; }

    public string? SerDireccionServ { get; set; }

    public string? SerNumero { get; set; }

    public string? SerLocalidadServ { get; set; }

    public DateTime? SerFechaAlta { get; set; }

    public DateTime? SerFechaTerminacion { get; set; }

    public int? ParCfDep { get; set; }

    public double? Importe { get; set; }
}
