using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasRecibida
{
    public int FarClave { get; set; }

    public string? FarSerie { get; set; }

    public string? FarNumero { get; set; }

    public DateTime? FarFecha { get; set; }

    public int? FarCfPrv { get; set; }

    public int? FarCfPrd { get; set; }

    public int? FarCfPrc { get; set; }

    public string? FarConcepto { get; set; }

    public double? FarBaseImponible { get; set; }

    public string? FarCfFri { get; set; }

    public double? FarImporte { get; set; }

    public bool? FarImputaConta { get; set; }

    public DateTime? FarFecRecepcion { get; set; }

    public int? FarCfCg { get; set; }

    public string? FarNjustificante { get; set; }

    public bool? FarEnContabilidad { get; set; }

    public int? FarCfPfp { get; set; }

    public int? FarCfLla { get; set; }

    public string? FarVigencia { get; set; }

    public string? ImpNombreproveedor { get; set; }

    public string? ImpCuentagasto { get; set; }

    public string? ImpLetradepartamento { get; set; }

    public int? ImpNumeroservicio { get; set; }

    public int? ImpNumeromantenimiento { get; set; }

    public string? FarTipoImpuestoId { get; set; }

    public double? FarRetencionGarantia { get; set; }

    public string? ImpLlamada { get; set; }

    public DateTime? FarFechaVencimiento { get; set; }

    public bool FarSituacionPago { get; set; }

    public DateTime? FarFecIva { get; set; }

    public virtual TProductosCompra? FarCfPrcNavigation { get; set; }

    public virtual ICollection<TFacturasRecibidasLinea> TFacturasRecibidasLineas { get; set; } = new List<TFacturasRecibidasLinea>();
}
