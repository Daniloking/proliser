using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpCoste
{
    public int TmpCostesId { get; set; }

    public int EmpleadoId { get; set; }

    public string? Tipo { get; set; }

    public int? Nsvm { get; set; }

    public string? TituloFila { get; set; }

    public int? Dpto { get; set; }

    public int? TipoLinea { get; set; }

    public int? Nhoras { get; set; }

    public double? Nmm { get; set; }

    public DateTime? Fecha { get; set; }

    public double? Benef { get; set; }

    public double? Porsvta { get; set; }

    public double? PorCostes { get; set; }

    public double? Tcostes { get; set; }

    public double? Porgastosg { get; set; }

    public double? Porgastosdpto { get; set; }

    public double? Horase { get; set; }

    public double? Prod { get; set; }

    public double? Submat { get; set; }

    public double? Porcomis { get; set; }

    public double? Comis { get; set; }

    public int? Orden { get; set; }

    public double? Importef { get; set; }

    public string? TipoLinea2 { get; set; }

    public DateTime? Fechau { get; set; }

    public DateTime? Fechaa { get; set; }

    public int? Estado { get; set; }

    public double? PorGg { get; set; }

    public double? PorDpto { get; set; }

    public double? PorGgi { get; set; }

    public double? PorDptoi { get; set; }

    public int? UltimaFacturaId { get; set; }

    public string? Obs { get; set; }

    public DateTime? Fechau2 { get; set; }

    public double? PorFact { get; set; }

    public double? PorceCostes { get; set; }
}
