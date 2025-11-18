using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class THistoricoPrestoSql
{
    public int Id { get; set; }

    public string? NumeroServicio { get; set; }

    public string? IdSubcontrata { get; set; }

    public string? Subcontrata { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? SM { get; set; }

    public string? SId { get; set; }

    public string? CodigoPartida { get; set; }

    public string? Resumen { get; set; }

    public double? CanPres { get; set; }

    public double? CanCertAct { get; set; }

    public double? CanCert { get; set; }

    public string? Ud { get; set; }

    public double? Cert { get; set; }

    public double? ImpPres { get; set; }

    public double? ImpCertAct { get; set; }

    public double? ImpCert { get; set; }

    public double? PorCertPres { get; set; }

    public string? Subcontrata2 { get; set; }

    public int? Ags { get; set; }

    public int? Rst { get; set; }

    public int? Ver { get; set; }

    public double? UdPresSubcont { get; set; }

    public double? UdSubcontCert { get; set; }

    public double? PrecioUdSubcont { get; set; }

    public string? TextoPartida { get; set; }

    public int? Puntos { get; set; }

    public string? SubcontrataModif { get; set; }

    public double? ImpCertProl { get; set; }

    public double? ImpCertSub { get; set; }

    public double? CanCertModif { get; set; }

    public string? Naturaleza { get; set; }
}
