using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ObrasCosteSub
{
    public string Tipo { get; set; } = null!;

    public int Num { get; set; }

    public double? SubNoFact { get; set; }
}
