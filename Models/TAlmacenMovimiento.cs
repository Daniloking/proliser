using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TAlmacenMovimiento
{
    public int AlmClave { get; set; }

    public int? AlmCfPrd { get; set; }

    public int? AlmCfAlmorigen { get; set; }

    public int? AlmCfAlmdestino { get; set; }

    public DateTime? AlmFecha { get; set; }

    public double? AlmCantidad { get; set; }

    public int? AlmTipo { get; set; }

    public double? AlmPrecio { get; set; }

    public DateTime? AlmFechaReg { get; set; }

    public int? AlmCfPpm { get; set; }

    public int? AlmCfAlm { get; set; }

    public string? AlmTipoDes { get; set; }

    public int? AlmCfPpmsp { get; set; }

    public int? SerClave { get; set; }

    public int? ManClave { get; set; }

    /// <summary>
    /// clave de la linea de la factura de productos
    /// </summary>
    public int? AlmCfFpl { get; set; }

    public string? ImpCodProducto { get; set; }

    public string? ImpCodAlmacen { get; set; }

    public string? ImpClasemov { get; set; }

    public string? ImpTipomov { get; set; }

    public virtual TAlmacene? AlmCfAlmdestinoNavigation { get; set; }

    public virtual TAlmacene? AlmCfAlmorigenNavigation { get; set; }

    public virtual TProducto? AlmCfPrdNavigation { get; set; }
}
