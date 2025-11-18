using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpinformespublicidadPto
{
    public string Mes { get; set; } = null!;

    public int Ann { get; set; }

    public int EmpleadoId { get; set; }

    public int? Mesn { get; set; }

    public int? Ptorealizados { get; set; }

    public int? Ptoaprobados { get; set; }
}
