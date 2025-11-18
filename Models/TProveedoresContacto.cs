using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TProveedoresContacto
{
    public int PrcClave { get; set; }

    public int? PrcCfPrd { get; set; }

    public string? PrcNombre { get; set; }

    public string? PrcApellidos { get; set; }

    public string? PrcTelefono { get; set; }

    public string? PrcTelefono2 { get; set; }

    public string? PrcMovil { get; set; }

    public string? PrcFax { get; set; }

    public string? PrcEmail { get; set; }

    public string? PrcCargo { get; set; }

    public string? PrcObservaciones { get; set; }

    public byte? PrcEnActivo { get; set; }

    public bool? PrcNoquieremailing { get; set; }

    public virtual TProveedoresDireccione? PrcCfPrdNavigation { get; set; }
}
