using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpCostesOrden
{
    public int EmpleadoId { get; set; }

    public int Svm { get; set; }

    public string Tipo { get; set; } = null!;

    public int? Orden { get; set; }

    public string? OrdenA { get; set; }

    public double? OrdenN { get; set; }
}
