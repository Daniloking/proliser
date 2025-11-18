using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VwtmpCostesPercentCostesDpto
{
    public int TmpCostesId { get; set; }

    public int EmpleadoId { get; set; }

    public string? Tipo { get; set; }

    public int? Nsvm { get; set; }

    public double? Tcostes { get; set; }

    public int? Dpto { get; set; }

    public int? TipoLinea { get; set; }

    public string? TituloFila { get; set; }

    public double? Porcecost { get; set; }

    public double? Porcefact { get; set; }
}
