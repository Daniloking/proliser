using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TAlmacene
{
    public int AlClave { get; set; }

    public string? AlCodigo { get; set; }

    public string? AlDescripcion { get; set; }

    public string? AlmacenAplicacionAnt { get; set; }

    public int? AlmacenOrigen { get; set; }

    public virtual ICollection<TAlmacenMovimiento> TAlmacenMovimientoAlmCfAlmdestinoNavigations { get; set; } = new List<TAlmacenMovimiento>();

    public virtual ICollection<TAlmacenMovimiento> TAlmacenMovimientoAlmCfAlmorigenNavigations { get; set; } = new List<TAlmacenMovimiento>();

    public virtual ICollection<TControlAlmacen> TControlAlmacens { get; set; } = new List<TControlAlmacen>();

    public virtual ICollection<TPartesPorMatricula> TPartesPorMatriculas { get; set; } = new List<TPartesPorMatricula>();
}
