using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasProducto
{
    public int FapClave { get; set; }

    public string? FapSerie { get; set; }

    public string? FapNumero { get; set; }

    public DateTime? FapFecha { get; set; }

    public int? FapCfCli { get; set; }

    public string? FapConcepto { get; set; }

    public double? FapBaseImponible { get; set; }

    public int? FapCfFpi { get; set; }

    public double? FapImporte { get; set; }

    public bool? FapImputaConta { get; set; }

    public DateTime? FapFecRecepcion { get; set; }

    public int? FapCfCi { get; set; }

    public double? FapDtoProntoPago { get; set; }

    public int? FapCfClcfactura { get; set; }

    public string? FapContactoMercancia { get; set; }

    public bool? FapEnContabilidad { get; set; }

    public int? FapCfCfp { get; set; }

    public DateTime? FapFecEntregaTeorica { get; set; }

    public DateTime? FapFecVtoTeorica { get; set; }

    public DateTime? FapFecEntregaReal { get; set; }

    public DateTime? FapFecVtoReal { get; set; }

    public double? FapIva { get; set; }

    public bool? FapPagada { get; set; }

    public decimal? ImpNpedido { get; set; }

    public string? ImpNumeroletrafactura { get; set; }

    public double? ImpTotalfacturaprod { get; set; }

    public bool? FapCreadoPdf { get; set; }

    public string? ImpClientecodigo { get; set; }

    public double? ImpIva { get; set; }

    public string? ImpContactonombre { get; set; }

    public string? ImpFormapago { get; set; }

    public string? ImpOtro1 { get; set; }

    public string? FapComentario { get; set; }

    public virtual ICollection<TFacturasProductosLinea> TFacturasProductosLineas { get; set; } = new List<TFacturasProductosLinea>();
}
