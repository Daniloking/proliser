using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TParametrosAplicacion
{
    public int ParametroId { get; set; }

    public string? Descripcion { get; set; }

    public string? Dato { get; set; }
}
