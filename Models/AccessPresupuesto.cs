using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class AccessPresupuesto
{
    public double? NºPresupuesto { get; set; }

    public int? IdCliente { get; set; }

    public string? Cliente { get; set; }

    public string? PersonaDeContacto { get; set; }

    public string? Telefono1 { get; set; }

    public string? Telefono2 { get; set; }

    public string? Fax { get; set; }

    public decimal? Precio { get; set; }

    public DateTime? FechaPto { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public string? Comercial { get; set; }

    public string? OrigenLlamada { get; set; }

    public string? LocalPresupuestado { get; set; }

    public string? DireccionPto { get; set; }

    public string? Localidad { get; set; }

    public string? Limpieza { get; set; }

    public string? Proteccion { get; set; }

    public string? Pintura { get; set; }

    public string? Observaciones { get; set; }

    public string? Via { get; set; }

    public string? Denegado { get; set; }

    public DateTime? FechaDenegacion { get; set; }

    public string? MotivoDenegacion { get; set; }

    public string? FaxCarta { get; set; }

    public decimal? MantUnitario { get; set; }

    public decimal? CuotaMensual { get; set; }

    public string? DirCliente { get; set; }

    public string? LocalidadCliente { get; set; }

    public string? CdgoPostalCliente { get; set; }

    public double? ControlDeEnvio { get; set; }

    public string? FormaDePago { get; set; }

    public double? Vencimiento { get; set; }

    public string? Telefono3 { get; set; }

    public string? Persona2 { get; set; }

    public string? Persona3 { get; set; }

    public string? EmpresaSub { get; set; }

    public string? PersonaSub { get; set; }

    public string? MedioSub { get; set; }

    public DateTime? FechaSub { get; set; }

    public DateTime? FechaLlamada { get; set; }

    public string? NComer { get; set; }

    public double? Duracion { get; set; }

    public string? CogidoPor { get; set; }

    public string? NCliente { get; set; }

    public string? Fijo11 { get; set; }

    public string? Fijo21 { get; set; }

    public string? Fijo31 { get; set; }

    public string? Movil1 { get; set; }

    public string? Movil2 { get; set; }

    public string? Movil3 { get; set; }

    public string? ComentarioP1 { get; set; }

    public string? ComentarioP2 { get; set; }

    public string? ComentarioP3 { get; set; }

    public string? EMailP1 { get; set; }

    public string? EMailP2 { get; set; }

    public string? EMailP3 { get; set; }

    public double? ImporteSub { get; set; }

    public int? IdDirCliente { get; set; }

    public int? IdComercial { get; set; }
}
