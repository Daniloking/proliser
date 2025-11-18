using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpPedidoFurgonetum
{
    public int? EmpleadoId { get; set; }

    public int? ClaveProducto { get; set; }

    public int? ClaveFurgoneta { get; set; }

    public string? Furgoneta { get; set; }

    public int? Cantidad { get; set; }
}
