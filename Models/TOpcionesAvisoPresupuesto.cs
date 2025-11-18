using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TOpcionesAvisoPresupuesto
{
    public int OpcionesClave { get; set; }

    public int OpcionesDepartamento { get; set; }

    public int OpcionesEmpleadoAgenda { get; set; }

    public int OpcionesProximaLlamada { get; set; }

    public int OpcionesTipoCliente { get; set; }

    public int OpcionesComercial { get; set; }
}
