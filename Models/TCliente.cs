using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TCliente
{
    public int CliClave { get; set; }

    public string? CliCodigo { get; set; }

    public string? CliNombreFiscal { get; set; }

    public DateTime? CliFecPrimerContacto { get; set; }

    public DateTime? CliFecAlta { get; set; }

    public string? CliNifcif { get; set; }

    public int? CliCfCfp { get; set; }

    public int? CliVencimientoPago { get; set; }

    public int? CliVencimientoEntrega { get; set; }

    public int? CliCfEti { get; set; }

    public int? CliCfEm { get; set; }

    public int? CliCfLla { get; set; }

    public string? CliBanco { get; set; }

    public string? CliSucursal { get; set; }

    public string? CliDc { get; set; }

    public string? CliCuenta { get; set; }

    public string? CliIban { get; set; }

    public int? CliCfPro { get; set; }

    public bool? CliAlbaran { get; set; }

    public double? CliRetencion { get; set; }

    public int? CliCfIva { get; set; }

    public int? CliCfClt { get; set; }

    public int? CliCopiasFactura { get; set; }

    public double? CliDescuento { get; set; }

    public int? CliCfCle { get; set; }

    public int? CliCfCi { get; set; }

    public string? CliObservaciones { get; set; }

    public decimal? ClaveimportacionPotenciales { get; set; }

    public string? CodEmpImportacion { get; set; }

    public string? ImpCodanterior { get; set; }

    public int? ImpCodanteriorInt { get; set; }

    public int? CliIdioma { get; set; }

    public string CliPais { get; set; } = null!;

    public string? Bic { get; set; }

    public string? CliObservacionesPresupuesto { get; set; }

    public string? CliObservacionesFacturacion { get; set; }

    public string? CliObservacionesPartes { get; set; }

    public bool CliSeguimientoPresupuesto { get; set; }

    public bool? CliReclamacionFact { get; set; }

    public string? CliEmailopt { get; set; }

    public int? CliFactElectronica { get; set; }

    public virtual TClientesFormasPago? CliCfCfpNavigation { get; set; }

    public virtual TClientesTipo? CliCfCltNavigation { get; set; }

    public virtual TEmpleado? CliCfEmNavigation { get; set; }

    public virtual TPropietario? CliCfProNavigation { get; set; }

    public virtual ICollection<TClientesDescuento> TClientesDescuentos { get; set; } = new List<TClientesDescuento>();
}
