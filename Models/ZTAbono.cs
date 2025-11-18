using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class ZTAbono
{
    public int AboClave { get; set; }

    public int? AboCfFac { get; set; }

    public string? AboNumero { get; set; }

    public DateTime? AboFecha { get; set; }

    public decimal? AboImporte { get; set; }
}
