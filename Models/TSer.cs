using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TSer
{
    public decimal SerCvia { get; set; }

    public string SerClasevia { get; set; } = null!;

    public string? SerParticulavia { get; set; }

    public string SerNombrevia { get; set; } = null!;

    public decimal? SerCp { get; set; }

    public int? SerCfTser { get; set; }
}
