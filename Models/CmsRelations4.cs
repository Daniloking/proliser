using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class CmsRelations4
{
    public decimal Parentid { get; set; }

    public decimal Childid { get; set; }

    public decimal Ismember { get; set; }

    public decimal? Ordinal { get; set; }

    public decimal Relationshipid { get; set; }
}
