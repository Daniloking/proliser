using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProducto
{
    public int PrdClave { get; set; }

    public int? PrdCfProveedor { get; set; }

    public string? PrdCodigo { get; set; }

    public string? PrdNombre { get; set; }

    public string? PrdDescripcion { get; set; }

    public int? PrdStockMin { get; set; }

    public double? PrdUnidad { get; set; }

    public string? PrdUniBase { get; set; }

    public string? PrdGama { get; set; }

    public string? PrdRiesgo { get; set; }

    public virtual ICollection<TAlmacenMovimiento> TAlmacenMovimientos { get; set; } = new List<TAlmacenMovimiento>();

    public virtual ICollection<TControlAlmacen> TControlAlmacens { get; set; } = new List<TControlAlmacen>();

    public virtual ICollection<TFacturasProductosLinea> TFacturasProductosLineas { get; set; } = new List<TFacturasProductosLinea>();

    public virtual ICollection<TPartesPmservicioProducto> TPartesPmservicioProductos { get; set; } = new List<TPartesPmservicioProducto>();

    public virtual TProductosCompra? TProductosCompra { get; set; }

    public virtual TProductosVentum? TProductosVentum { get; set; }

    public virtual ICollection<ZTProductosUdCompra> ZTProductosUdCompras { get; set; } = new List<ZTProductosUdCompra>();
}
