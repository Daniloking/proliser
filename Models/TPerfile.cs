using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPerfile
{
    public int PerClave { get; set; }

    public string? PerCodigo { get; set; }

    public string? PerDescripcion { get; set; }

    public virtual ICollection<TEmpleado> TEmpleados { get; set; } = new List<TEmpleado>();
}
