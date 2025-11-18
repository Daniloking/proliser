using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TContrato
{
    public int CtoClave { get; set; }

    public string? CtoCodigo { get; set; }

    public int? CtoCfCli { get; set; }

    public int? CtoCfPrv { get; set; }

    public int? CtoCfPre { get; set; }

    public DateTime? CtoFechaFirmaProliser { get; set; }

    public DateTime? CtoFechaFirma { get; set; }

    public DateTime? CtoFechaEnvio { get; set; }

    public DateTime? CtoFechaRecepcion { get; set; }

    public string? CtoObservaciones { get; set; }
}
