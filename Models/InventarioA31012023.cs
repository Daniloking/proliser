using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class InventarioA31012023
{
    public string? Codigo { get; set; }

    public string? Proveedor { get; set; }

    public string? Producto { get; set; }

    public double? Precio { get; set; }

    public double ExistenciasMesAnterior { get; set; }

    public double ConsumosMesActual { get; set; }

    public double ComprasMesActual { get; set; }

    public double VentasMesActual { get; set; }

    public double InventarioEnLitros { get; set; }

    public DateTime? FechaFinPrecioProducto { get; set; }

    public string? Riesgo { get; set; }
}
