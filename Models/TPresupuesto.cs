using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPresupuesto
{
    public int PreClave { get; set; }

    public int? PreCfPre { get; set; }

    public int? PreCfSer { get; set; }

    public string? PreMiRef { get; set; }

    public string? PreTitulo { get; set; }

    public int? PreCfEm { get; set; }

    public int? PreCfCli { get; set; }

    public int? PreCfCdr { get; set; }

    public string? PreLocal { get; set; }

    public int? PreCfTv { get; set; }

    public string? PreDireccionServ { get; set; }

    public string? PreNumero { get; set; }

    public string? PreLocalidadServ { get; set; }

    public int? PreCfPrv { get; set; }

    public int? PreCfPed { get; set; }

    public DateTime? PreFechaLlamada { get; set; }

    public DateTime? PreFechaFirma { get; set; }

    public DateTime? PreFechaAprobacion { get; set; }

    public int? PreCfEmcomercial { get; set; }

    public int? PreCfLla { get; set; }

    public int? PreVencimiento { get; set; }

    public double? PrePrecio { get; set; }

    public int? PreDuracion { get; set; }

    public double? PreMantUnitario { get; set; }

    public bool? PreMantUnitarioAceptado { get; set; }

    public double? PreCuotaMensual { get; set; }

    public bool? PreCuotaMensualAceptado { get; set; }

    public int? PreDenegado { get; set; }

    public bool? PreFax { get; set; }

    public bool? PreCarta { get; set; }

    public bool? PreEmail { get; set; }

    public DateTime? PreFechaAlta { get; set; }

    public double? PreImporteSub { get; set; }

    public string? PreObservaciones { get; set; }

    public int? PreCfEmtecnico { get; set; }

    public bool? PreEstado { get; set; }

    public string? PreObservacionesCli { get; set; }

    public string? ImpNcliente { get; set; }

    public string? ImpNombrecliente { get; set; }

    public string? Impnombrecomercial { get; set; }

    public string? ImpCodigoOrigenllamada { get; set; }

    public string? ImpTipovia { get; set; }

    public string? ImpCogidopor { get; set; }

    public string? ImpCodigoporCodigoemp { get; set; }

    public int? PreIdioma { get; set; }

    public bool PreTotales { get; set; }

    public int PreCfTser { get; set; }

    public int PreCfDdsId { get; set; }

    public int? CfpClave { get; set; }

    public virtual TClientesFormasPago? CfpClaveNavigation { get; set; }

    public virtual TEmpleado? PreCfEmNavigation { get; set; }

    public virtual ICollection<TPresupuestosCapitulo> TPresupuestosCapitulos { get; set; } = new List<TPresupuestosCapitulo>();

    public virtual ICollection<TPresupuestosContacto> TPresupuestosContactos { get; set; } = new List<TPresupuestosContacto>();

    public virtual ICollection<TPresupuestosLcomentario> TPresupuestosLcomentarios { get; set; } = new List<TPresupuestosLcomentario>();

    public virtual ICollection<TServicio> TServicios { get; set; } = new List<TServicio>();
}
