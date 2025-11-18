using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TDossier
{
    public int DssId { get; set; }

    public string DssNombre { get; set; } = null!;

    public int? DssDepartamento { get; set; }

    public string? DssRuta { get; set; }
}
