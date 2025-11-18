using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class TcTexto
{
    public int TextId { get; set; }

    public string TextTabla { get; set; } = null!;

    public string TextCampo { get; set; } = null!;

    public string TextTexto { get; set; } = null!;
}
