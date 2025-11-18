using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TFoto
{
    public int FoClave { get; set; }

    public int? FoTipo { get; set; }

    public int? FoMinimo { get; set; }

    public int? FoMaximo { get; set; }

    public string? FoRuta { get; set; }
}
