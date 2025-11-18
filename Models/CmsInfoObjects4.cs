using System;
using System.Collections.Generic;

namespace proliser.Models;

public partial class CmsInfoObjects4
{
    public decimal ObjectId { get; set; }

    public decimal ParentId { get; set; }

    public decimal TypeId { get; set; }

    public decimal OwnerId { get; set; }

    public string LastModifyTime { get; set; } = null!;

    public decimal ObjFlags { get; set; }

    public decimal? UserFlags { get; set; }

    public decimal? ScheduleStatus { get; set; }

    public string? NextRunTime { get; set; }

    public string? Aliases { get; set; }

    public string Crc { get; set; } = null!;

    public byte[] Properties { get; set; } = null!;

    public byte[]? SiGuid { get; set; }

    public byte[]? SiCuid { get; set; }

    public byte[]? SiRuid { get; set; }

    public decimal? SiInstanceObject { get; set; }

    public decimal? SiPluginObject { get; set; }

    public decimal? SiTable { get; set; }

    public decimal? SiHiddenObject { get; set; }

    public decimal? SiNameduser { get; set; }

    public decimal? SiRecurring { get; set; }

    public decimal? SiRunnableObject { get; set; }

    public byte[]? SiKeyword { get; set; }

    public decimal? SiKeywordisTruncated { get; set; }

    public byte[]? LovKey { get; set; }

    public byte[]? ObjName { get; set; }

    public decimal? ObjNameIsTruncated { get; set; }
}
