using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TMaterialSeguridad
{
    public int MaterialSeguridadId { get; set; }

    public string? Descripcion { get; set; }

    public string? Tipo { get; set; }

    public double? Valor { get; set; }
}
