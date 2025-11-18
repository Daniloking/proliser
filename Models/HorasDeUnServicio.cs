using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class HorasDeUnServicio
{
    public string? Codigo { get; set; }

    public string? Nombre { get; set; }

    public string? Apellidos { get; set; }

    public DateTime Fecha { get; set; }

    public decimal? HoraNormal { get; set; }

    public decimal? HoraExtra { get; set; }
}
