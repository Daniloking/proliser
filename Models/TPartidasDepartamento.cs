using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPartidasDepartamento
{
    public int PardClave { get; set; }

    public int? PardCfPar { get; set; }

    public double? PardPorcent { get; set; }

    public int? PardCfDep { get; set; }

    public virtual TPartida? PardCfParNavigation { get; set; }
}
