using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProveedoresDireccione
{
    public int PrdClave { get; set; }

    public int PrdCfPrv { get; set; }

    public bool? PrdPrincipal { get; set; }

    public int? PrdCfTv { get; set; }

    public string? PrdNombre { get; set; }

    public string? PrdNumero { get; set; }

    public string? PrdPiso { get; set; }

    public string? PrdLocalidad { get; set; }

    public int? PrdCfPr { get; set; }

    public string? PrdCp { get; set; }

    public string? PrdTelefono { get; set; }

    public string? PrdMovil { get; set; }

    public string? PrdFax { get; set; }

    public string? PrdObservaciones { get; set; }

    public int? PrdCfPa { get; set; }

    public virtual TProveedore PrdCfPrvNavigation { get; set; } = null!;

    public virtual ICollection<TProveedoresContacto> TProveedoresContactos { get; set; } = new List<TProveedoresContacto>();
}
