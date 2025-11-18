using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartida
{
    public int ParClave { get; set; }

    public int? ParCfSer { get; set; }

    public int? ParCfMan { get; set; }

    public int? ParCfAct { get; set; }

    public int? ParCfDep { get; set; }

    public string? ParCodigo { get; set; }

    public string? ParTitulo { get; set; }

    public double? ParMetrosPto { get; set; }

    public double? ParMetros { get; set; }

    public double? ParMetrosFacturados { get; set; }

    public int? ParTipoUnidad { get; set; }

    public double? ParPrecioUd { get; set; }

    public int? ParCfPrv { get; set; }

    public double? ParPrecioSub { get; set; }

    public DateTime? ParFechaPetSub { get; set; }

    public string? ParComentarios { get; set; }

    public double? ParCosteLmp { get; set; }

    public double? ParCosteRst { get; set; }

    public double? ParCosteMet { get; set; }

    public double? ParCosteVer { get; set; }

    public double? ParCosteLmpi { get; set; }

    public double? ParCosteRsti { get; set; }

    public double? ParCosteMeti { get; set; }

    public double? ParCosteVeri { get; set; }

    public int? ParCfFas { get; set; }

    public string? ImpDepartamento { get; set; }

    public string? ImpActividad { get; set; }

    public string? ImpTipounidad { get; set; }

    public string? ImpNfactura { get; set; }

    public virtual TMantenimiento? ParCfManNavigation { get; set; }

    public virtual TServicio? ParCfSerNavigation { get; set; }

    public virtual ICollection<TFacturasServiciosLinea> TFacturasServiciosLineas { get; set; } = new List<TFacturasServiciosLinea>();

    public virtual ICollection<TPartidasDepartamento> TPartidasDepartamentos { get; set; } = new List<TPartidasDepartamento>();
}
