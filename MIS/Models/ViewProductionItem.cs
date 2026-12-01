using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewProductionItem
{
    public int MaterialId { get; set; }

    public int Clientid { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string? MaterialName { get; set; }

    public string? MaterialSpecs { get; set; }

    public string? MaterialType { get; set; }

    public string? MaterialGroupName { get; set; }

    public string? BaseUnit { get; set; }

    public string? SalesUnit { get; set; }

    public string? OrderUnit { get; set; }

    public short? IsBlock { get; set; }

    public string? MaterialTypeCode { get; set; }
}
