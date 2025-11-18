using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasServiciosLinea
{
    public int FslClave { get; set; }

    public int? FslCfFas { get; set; }

    public int? FslCfPar { get; set; }

    public double? FslUnidades { get; set; }

    public double? FslPrecioUnidad { get; set; }

    public double? FslImporteTotal { get; set; }

    public double? FslCosteLmp { get; set; }

    public double? FslCosteRst { get; set; }

    public double? FslCosteMet { get; set; }

    public double? FslCosteVer { get; set; }

    public double? FslCosteLmpi { get; set; }

    public double? FslCosteRsti { get; set; }

    public double? FslCosteMeti { get; set; }

    public double? FslCosteVeri { get; set; }

    public double? FslCosteLmpacumulado { get; set; }

    public double? FslCosteRstacumulado { get; set; }

    public double? FslCosteMetacumulado { get; set; }

    public double? FslCosteVeracumulado { get; set; }

    public double? FslCosteLmpdx { get; set; }

    public double? FslCosteRstdx { get; set; }

    public double? FslCosteMetdx { get; set; }

    public double? FslCosteVerdx { get; set; }

    public double? FslTotalAcumulado { get; set; }

    public double? FslUnidadesAcumulado { get; set; }

    public decimal? ImpNservicio { get; set; }

    public decimal? ImpNmantenimiento { get; set; }

    public int? ImpIdDetalleServicio { get; set; }

    public string? ImpEsB { get; set; }

    public virtual TPartida? FslCfParNavigation { get; set; }

    public virtual TFacturasServicio FslClaveNavigation { get; set; } = null!;
}
