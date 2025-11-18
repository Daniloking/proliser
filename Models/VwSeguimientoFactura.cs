using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VwSeguimientoFactura
{
    public string? CodCliente { get; set; }

    public string? EmailReclamacion { get; set; }

    public int? Contacto { get; set; }

    public int Clave { get; set; }

    public string? NumCompleto { get; set; }

    public string? Serie { get; set; }

    public string? NumFactura { get; set; }

    public DateTime? Fecha { get; set; }

    public double? Importe { get; set; }

    public double? Timporte { get; set; }

    public DateTime? FechaEntregaReal { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public string? FormaPago { get; set; }

    public DateTime? FechaEntregaTeorica { get; set; }
}
