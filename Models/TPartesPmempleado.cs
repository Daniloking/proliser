using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartesPmempleado
{
    public int PpmeId { get; set; }

    public int PpmeCfPpm { get; set; }

    public int PpmeCfEmpleado { get; set; }

    public virtual TEmpleado PpmeCfEmpleadoNavigation { get; set; } = null!;
}
