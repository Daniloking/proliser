using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TClientesTipo
{
    public int CltClave { get; set; }

    public string? CltCodigo { get; set; }

    public string? CltDescripcion { get; set; }

    public virtual ICollection<TCliente> TClientes { get; set; } = new List<TCliente>();
}
