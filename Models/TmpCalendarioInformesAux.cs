using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpCalendarioInformesAux
{
    public int InfcalendarioId { get; set; }

    public DateTime? FechaVtoTeoricoRetencion { get; set; }

    public double? ImporteRetencion { get; set; }

    public string? Usuario { get; set; }
}
