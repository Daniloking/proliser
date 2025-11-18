using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TMaterialSeguridadMovimiento
{
    public int MaterialSeguridadMovimientoId { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public int? EmpleadoId { get; set; }

    public int? MaterialId { get; set; }

    public double? Unidades { get; set; }

    public string? MotivoEntrega { get; set; }

    public double? Importe { get; set; }
}
