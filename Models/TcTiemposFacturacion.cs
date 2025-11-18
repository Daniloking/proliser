using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcTiemposFacturacion
{
    public int TfaClave { get; set; }

    public int? TfaNumFacturas { get; set; }

    public string? TfaCodigo { get; set; }

    public string? TfaDescripcion { get; set; }
}
