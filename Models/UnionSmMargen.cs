using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class UnionSmMargen
{
    public string Tipo { get; set; } = null!;

    public int Servicio { get; set; }

    public int Mantenimiento { get; set; }
}
