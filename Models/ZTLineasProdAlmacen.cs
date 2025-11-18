using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ZTLineasProdAlmacen
{
    public int LpClave { get; set; }

    public int? LpCfAl { get; set; }

    public int? LpCfPrd { get; set; }

    public int? LpCantidad { get; set; }

    public int? LpStockMin { get; set; }
}
