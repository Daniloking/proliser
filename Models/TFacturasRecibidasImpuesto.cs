using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFacturasRecibidasImpuesto
{
    public int FriClave { get; set; }

    public string? FriCodigo { get; set; }

    public string? FriDescripcion { get; set; }

    public decimal? FriValor { get; set; }
}
