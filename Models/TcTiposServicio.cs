using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcTiposServicio
{
    public int SeClave { get; set; }

    public string? SeCodigo { get; set; }

    public string? SeDescripcion { get; set; }

    public virtual ICollection<TServicio> TServicios { get; set; } = new List<TServicio>();
}
