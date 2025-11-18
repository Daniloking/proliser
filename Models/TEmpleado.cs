using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TEmpleado
{
    public int EmClave { get; set; }

    public string? EmCodigo { get; set; }

    public string? EmNombre { get; set; }

    public string? EmApellidos { get; set; }

    public string? EmUsuario { get; set; }

    public string? EmPassword { get; set; }

    public string? EmNss { get; set; }

    public DateTime? EmFecAlta { get; set; }

    public DateTime? EmFecBaja { get; set; }

    public DateTime? EmFecUltimaRenov { get; set; }

    public string? EmTelefono1 { get; set; }

    public string? EmTelefono2 { get; set; }

    public string? EmMovil { get; set; }

    public string? EmEmail { get; set; }

    public int? EmTipoVia { get; set; }

    public string? EmCalle { get; set; }

    public string? EmNumero { get; set; }

    public string? EmPiso { get; set; }

    public string? EmLocalidad { get; set; }

    public int? EmCfPr { get; set; }

    public int? EmCfPa { get; set; }

    public string? EmCp { get; set; }

    public string? EmEstadoCivil { get; set; }

    public string? EmHijos { get; set; }

    public DateTime? EmFecNac { get; set; }

    public string? EmDni { get; set; }

    public string? EmCarnet { get; set; }

    public DateTime? EmFcarnet { get; set; }

    public int? EmCfDep { get; set; }

    public int? EmCfDet { get; set; }

    public string? EmCargo { get; set; }

    public int? EmCfPer { get; set; }

    public string? EmBotas { get; set; }

    public string? EmPantalon { get; set; }

    public string? EmChaqueta { get; set; }

    public string? EmMono { get; set; }

    public string? EmCamiseta { get; set; }

    public string? EmBanco { get; set; }

    public string? EmDirBanco { get; set; }

    public string? EmCc { get; set; }

    public string? EmFoto { get; set; }

    public bool? EmTecnico { get; set; }

    public bool? EmComercial { get; set; }

    public string? EmObservaciones { get; set; }

    public int? EmRellenaParte { get; set; }

    public byte[]? EmFotoCrystal { get; set; }

    public bool? EmMedicion { get; set; }

    public int? ImpCodigonum { get; set; }

    public string? EmForro { get; set; }

    public string? EmChaleco { get; set; }

    public string? EmTrajeAgua { get; set; }

    public virtual TPerfile? EmCfPerNavigation { get; set; }

    public virtual ICollection<TCliente> TClientes { get; set; } = new List<TCliente>();

    public virtual ICollection<TEmpleadosCoste> TEmpleadosCostes { get; set; } = new List<TEmpleadosCoste>();

    public virtual ICollection<TParteIcontrolHora> TParteIcontrolHoras { get; set; } = new List<TParteIcontrolHora>();

    public virtual ICollection<TPartesIndividuale> TPartesIndividuales { get; set; } = new List<TPartesIndividuale>();

    public virtual ICollection<TPartesPmempleado> TPartesPmempleados { get; set; } = new List<TPartesPmempleado>();

    public virtual ICollection<TPresupuesto> TPresupuestos { get; set; } = new List<TPresupuesto>();
}
