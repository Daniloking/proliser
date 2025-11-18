using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcTiposMantenimiento
{
    public int MaClave { get; set; }

    public string? MaCodigo { get; set; }

    public string? MaDescripcion { get; set; }

    public virtual ICollection<TMantenimiento> TMantenimientos { get; set; } = new List<TMantenimiento>();
}
