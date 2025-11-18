using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TPropietario
{
    public int ProClave { get; set; }

    public string ProCodigo { get; set; } = null!;

    public string? ProNombre { get; set; }

    public string? ProApellidos { get; set; }

    public string? ProContacto { get; set; }

    public string? ProCalle { get; set; }

    public string? ProNumero { get; set; }

    public string? ProPiso { get; set; }

    public string? ProLocalidad { get; set; }

    public string? ProCp { get; set; }

    public string? ProTelefono { get; set; }

    public string? ProMovil { get; set; }

    public string? ProFax { get; set; }

    public string? ProObservaciones { get; set; }

    public int? ProCfPr { get; set; }

    public string? ImpCodigoanterior { get; set; }

    public int? ImpCodigoanteriorint { get; set; }

    public virtual ICollection<TCliente> TClientes { get; set; } = new List<TCliente>();
}
