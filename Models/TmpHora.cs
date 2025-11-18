using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TmpHora
{
    public int EmpleadoId { get; set; }

    public int Num { get; set; }

    public int? EmpleadoCodigo { get; set; }

    public string? Claveparte { get; set; }

    public string? Empleado { get; set; }

    public double? Totalhn { get; set; }

    public double? Totalhe { get; set; }

    public double? Pphoran { get; set; }

    public double? Pphorae { get; set; }

    public double? TotalhorasnImp { get; set; }

    public double? TotalhoraseImp { get; set; }

    public string? Dpto { get; set; }

    public double? Totalmn { get; set; }

    public double? Totalme { get; set; }

    public DateTime? Fecha { get; set; }

    public int? ServicioId { get; set; }

    public int? MantenimientoId { get; set; }

    public string? Descripcion { get; set; }
}
