using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TMantenimiento
{
    public int ManClave { get; set; }

    public int? ManCfMan { get; set; }

    public int? ManCfEm { get; set; }

    public int? ManCfSer { get; set; }

    public int? ManCfPre { get; set; }

    public int? ManCfCli { get; set; }

    public int? ManCfCdr { get; set; }

    public int? ManCfClc { get; set; }

    public int? ManCfMa { get; set; }

    public int? ManCfPro { get; set; }

    public string? ManLocal { get; set; }

    public int? ManCfTv { get; set; }

    public string? ManDireccionServ { get; set; }

    public string? ManNumero { get; set; }

    public string? ManLocalidadServ { get; set; }

    public int? ManCfPrv { get; set; }

    public string? ManMiRef { get; set; }

    public DateTime? ManFechaAlta { get; set; }

    public DateTime? ManFechaPeticion { get; set; }

    public string? ManPedidoPor { get; set; }

    public DateTime? ManFechaLlamada { get; set; }

    public int? ManCfLla { get; set; }

    public DateTime? ManFechaInicio { get; set; }

    public DateTime? ManFechaFin { get; set; }

    public DateTime? ManFechaFinReal { get; set; }

    public string? ManCuotaMes { get; set; }

    public int? ManTipoContrato { get; set; }

    public int? ManCfTfa { get; set; }

    public string? ManCodOrigenLlamada { get; set; }

    public double? ManImporte { get; set; }

    public int? ManCfEmcomercial { get; set; }

    public double? ManPrecioSinIva { get; set; }

    public double? ManBaseComision { get; set; }

    public double? ManComision { get; set; }

    public string? ManObservaciones { get; set; }

    public string? ManTipoMantenimiento { get; set; }

    public int? ManTipoPago { get; set; }

    public string? ManCp { get; set; }

    public DateTime? ManFechaPrevista { get; set; }

    public DateTime? ManFechaReclamacion { get; set; }

    public string? ImpPropietariocodigo { get; set; }

    public string? ImpTipovia { get; set; }

    public string? ImpLimpieza { get; set; }

    public string? ImpPintura { get; set; }

    public string? ImpComercialcodigo { get; set; }

    public string? ImpOrigenllamada { get; set; }

    public string? ImpTiempofacturacion { get; set; }

    public string? ImpTipoconrato { get; set; }

    public string? ImpOtro1 { get; set; }

    public string? ImpOtro2 { get; set; }

    public int? ImpOtron1 { get; set; }

    public string? ImpCogidopor { get; set; }

    public DateTime? ManFechaRot { get; set; }

    public int ManCfTser { get; set; }

    public string? ManOfiContable { get; set; }

    public string? ManUniTramitadora { get; set; }

    public string? ManOrgGestor { get; set; }

    public virtual TcTiposMantenimiento? ManCfMaNavigation { get; set; }

    public virtual ICollection<TFacturasServicio> TFacturasServicios { get; set; } = new List<TFacturasServicio>();

    public virtual ICollection<TPartesIservicio> TPartesIservicios { get; set; } = new List<TPartesIservicio>();

    public virtual ICollection<TPartesPmservicioProducto> TPartesPmservicioProductos { get; set; } = new List<TPartesPmservicioProducto>();

    public virtual ICollection<TPartesPmservicio> TPartesPmservicios { get; set; } = new List<TPartesPmservicio>();

    public virtual ICollection<TPartida> TPartida { get; set; } = new List<TPartida>();
}
