using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcFestividade
{
    public int FesClave { get; set; }

    public DateTime FesFecha { get; set; }

    public int? FesCfDep { get; set; }
}
