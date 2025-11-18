using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessClientesContacto
{
    public int Id { get; set; }

    public string? NºDeCliente { get; set; }

    public string? Nombre { get; set; }

    public string? Dpto { get; set; }

    public string? Domicilio { get; set; }

    public string? Localidad { get; set; }

    public string? CodigoPostal { get; set; }

    public string? Fijo1 { get; set; }

    public string? Fijo2 { get; set; }

    public string? TlfMovil { get; set; }

    public string? Observaciones { get; set; }

    public string? Provincia { get; set; }

    public string? Fax { get; set; }

    public string? EEmail { get; set; }

    public bool? IComercial { get; set; }

    public bool? IFiscal { get; set; }

    public bool? IFacturas { get; set; }

    public bool? IFacturasPpal { get; set; }
}
