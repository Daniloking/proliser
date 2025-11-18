using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AntiguotFacturasNumero
{
    public int FanClave { get; set; }

    public int? FanTipoA { get; set; }

    public int? FanTipoP { get; set; }

    public int? FanTipoN { get; set; }

    public DateTime FanFecha { get; set; }
}
