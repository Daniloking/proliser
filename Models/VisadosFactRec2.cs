using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class VisadosFactRec2
{
    public decimal? FarNjustificante { get; set; }

    public DateTime? FarFecha { get; set; }

    public string? FarNumero { get; set; }

    public DateTime? Vencimiento { get; set; }

    public double? FarBaseImponible { get; set; }

    public string? PrvNombre { get; set; }

    public string? PrvVisadoEjecucion { get; set; }

    public string? PrvVisadoPrevencion { get; set; }

    public string? PrvVisadoImporte { get; set; }

    public string? FormaPago { get; set; }

    public string? CtaProv { get; set; }

    public double? Importe { get; set; }

    public int Id { get; set; }

    public int Clave { get; set; }
}
