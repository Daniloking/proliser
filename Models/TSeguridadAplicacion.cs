using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TSeguridadAplicacion
{
    public int SgapClave { get; set; }

    public string? SgapObjeto { get; set; }

    public int? Orden { get; set; }

    public string? Grupo { get; set; }

    public string? AccesosPermitidos { get; set; }
}
