using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasServicio
{
    public int FasClave { get; set; }

    public string? FasSerie { get; set; }

    public string? FasNumero { get; set; }

    public int? FasCfSer { get; set; }

    public int? FasCfMan { get; set; }

    public int? FasCfClc { get; set; }

    public DateTime? FasFecha { get; set; }

    public DateTime? FasFecEntregaReal { get; set; }

    public DateTime? FasFecVtoReal { get; set; }

    public DateTime? FasFecEntregaTeorica { get; set; }

    public DateTime? FasFecVtoTeorica { get; set; }

    public DateTime? FasFecRetencion { get; set; }

    public string? FasReferencia { get; set; }

    public double? FasRetencion { get; set; }

    public int? FasCfIva { get; set; }

    public bool? FasEnContabilidad { get; set; }

    public bool? FasPagada { get; set; }

    public int? FasCfCfp { get; set; }

    public int? FasDiasFentrega { get; set; }

    public int? FasDiasFvto { get; set; }

    public DateTime? FasFecEntregaRealRetencion { get; set; }

    public DateTime? FasFecVtoRealRetencion { get; set; }

    public DateTime? FasFecEntregaTeoricaRetencion { get; set; }

    public DateTime? FasFecVtoTeoricaRetencion { get; set; }

    public bool? FasImpresa { get; set; }

    public double? FasBilmp { get; set; }

    public double? FasBirst { get; set; }

    public double? FasBitotal { get; set; }

    public double? FasBiver { get; set; }

    public double? FasVimet { get; set; }

    public bool? FasPagadaRetencion { get; set; }

    public double? FasBitotallImpresion { get; set; }

    public double? FasIvaimpresion { get; set; }

    public double? FasIrpfimpresion { get; set; }

    public double? FasTotalFinalImpresion { get; set; }

    public double? FasIvaporImpresion { get; set; }

    public string? ImpNumerofacturaletra { get; set; }

    public bool? FasCreadoPdf { get; set; }

    public string? ImpContactoNombre { get; set; }

    public double? ImpIva { get; set; }

    public string? ImImpFormaPago { get; set; }

    public string? ImpClienteNombre { get; set; }

    public string? ImpClienteCodigo { get; set; }

    public string? ImpOtro1 { get; set; }

    public string? ImpOtro0 { get; set; }

    public double? Impotron1 { get; set; }

    public virtual TcTiposIva? FasCfIvaNavigation { get; set; }

    public virtual TMantenimiento? FasCfManNavigation { get; set; }

    public virtual TServicio? FasCfSerNavigation { get; set; }

    public virtual ICollection<TFacturasServiciosApunte> TFacturasServiciosApuntes { get; set; } = new List<TFacturasServiciosApunte>();

    public virtual TFacturasServiciosComentario? TFacturasServiciosComentario { get; set; }

    public virtual TFacturasServiciosImpago? TFacturasServiciosImpago { get; set; }

    public virtual TFacturasServiciosLinea? TFacturasServiciosLinea { get; set; }
}
