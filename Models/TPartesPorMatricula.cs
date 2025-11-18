using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartesPorMatricula
{
    public int PpmId { get; set; }

    public DateTime PpmFecha { get; set; }

    public int PpmCfAlmacenDestino { get; set; }

    public int? PpmKilometrosSalida { get; set; }

    public int? PpmKilometrosEntrada { get; set; }

    public string? PpmObservaciones { get; set; }

    public string? TotalHn { get; set; }

    public string? TotalHe { get; set; }

    public string? TotalParte { get; set; }

    public string? ImpMatricula { get; set; }

    public int? Impnparte { get; set; }

    public virtual TAlmacene PpmCfAlmacenDestinoNavigation { get; set; } = null!;
}
