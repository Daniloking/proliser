using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class Saldo430P2
{
    public string? Cliente { get; set; }

    public string? Factura { get; set; }

    public double? ImporteFactura { get; set; }

    public double? SaldoPendiente { get; set; }
}
