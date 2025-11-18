using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TClientesDescuento
{
    public int CldClave { get; set; }

    public int? CldCfCli { get; set; }

    public int? CldCfPrd { get; set; }

    public decimal? CldDescuento { get; set; }

    public decimal CldPrecio { get; set; }

    public virtual TCliente? CldCfCliNavigation { get; set; }
}
