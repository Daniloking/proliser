using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TServicio
{
    public int SerClave { get; set; }

    public int? SerCfSer { get; set; }

    public bool? SerCotratoVigente { get; set; }

    public int? SerCfPre { get; set; }

    public int? SerCfCli { get; set; }

    public int? SerCfCdr { get; set; }

    public int? SerCfSe { get; set; }

    public int? SerCfPro { get; set; }

    public string? SerLocal { get; set; }

    public int? SerCfTv { get; set; }

    public string? SerDireccionServ { get; set; }

    public string? SerNumero { get; set; }

    public string? SerLocalidadServ { get; set; }

    public int? SerCfPrv { get; set; }

    public string? SerMiRef { get; set; }

    public DateTime? SerFechaAlta { get; set; }

    public DateTime? SerFechaTerminacion { get; set; }

    public bool? SerLimpieza { get; set; }

    public bool? SerPintura { get; set; }

    public int? SerProteccion { get; set; }

    public double? SerImporte { get; set; }

    public int? SerCfEmcomercial { get; set; }

    public int? SerCfLla { get; set; }

    public double? SerPrecioSinIva { get; set; }

    public double? SerBaseComision { get; set; }

    public double? SerComision { get; set; }

    public int? SerCfEm { get; set; }

    public int? SerCfClc { get; set; }

    public DateTime? SerFechaPeticion { get; set; }

    public string? SerObservaciones { get; set; }

    public string? SerPedidoPor { get; set; }

    public DateTime? SerFechaLlamada { get; set; }

    public string? SerCodOrigenLlamada { get; set; }

    public int? SerTipoFactura { get; set; }

    public string? SerCp { get; set; }

    public bool? SerCristales { get; set; }

    public DateTime? SerFechaPrevista { get; set; }

    public string? SerManCuotaMes { get; set; }

    public DateTime? SerManFechaInicio { get; set; }

    public DateTime? SerManFechaFin { get; set; }

    public int? SerManCfTfa { get; set; }

    public int? SerManTipoPago { get; set; }

    public int? SerManTipoContrato { get; set; }

    public DateTime? SerFechaReclamacion { get; set; }

    public string? ImpCodigopropietario { get; set; }

    public string? ImpTipovia { get; set; }

    public string? ImpLimpieza { get; set; }

    public string? ImpPintura { get; set; }

    public string? ImpCodigocomercial { get; set; }

    public string? ImpOrigenllamada { get; set; }

    public string? ImpTiempofacturacion { get; set; }

    public string? ImpTipocontrato { get; set; }

    public string? ImpOtro1 { get; set; }

    public string? ImpOtro2 { get; set; }

    public int? ImpOtro3Num { get; set; }

    public DateTime? SerFechaRot { get; set; }

    public int SerCfTser { get; set; }

    public string? SerOfiContable { get; set; }

    public string? SerUniTramitadora { get; set; }

    public string? SerOrgGestor { get; set; }

    public virtual TPresupuesto? SerCfPreNavigation { get; set; }

    public virtual TcTiposServicio? SerCfSeNavigation { get; set; }

    public virtual ICollection<TFacturasServicio> TFacturasServicios { get; set; } = new List<TFacturasServicio>();

    public virtual ICollection<TPartesIservicio> TPartesIservicios { get; set; } = new List<TPartesIservicio>();

    public virtual ICollection<TPartesPmservicioProducto> TPartesPmservicioProductos { get; set; } = new List<TPartesPmservicioProducto>();

    public virtual ICollection<TPartesPmservicio> TPartesPmservicios { get; set; } = new List<TPartesPmservicio>();

    public virtual ICollection<TPartida> TPartida { get; set; } = new List<TPartida>();
}
