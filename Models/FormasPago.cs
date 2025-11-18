using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class FormasPago
{
    public string? CodigoPago { get; set; }

    public string? TipoDePago { get; set; }

    public string? Banco { get; set; }

    public string? Proliser { get; set; }

    public string? DireccionBanco { get; set; }

    public string? CodigoPostalBanco { get; set; }

    public string? LocalidadBanco { get; set; }

    public string? CC { get; set; }

    public string? DigitosControlBanco { get; set; }
}
