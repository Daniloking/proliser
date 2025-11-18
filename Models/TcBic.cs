using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcBic
{
    public string Banco { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Bic { get; set; }
}
