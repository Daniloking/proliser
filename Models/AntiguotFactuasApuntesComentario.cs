using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AntiguotFactuasApuntesComentario
{
    public int ApcClave { get; set; }

    public int? ApcCfApu { get; set; }

    public string? ApcComentario { get; set; }

    public DateTime? ApcFecha { get; set; }

    public int? ApcCfEm { get; set; }
}
