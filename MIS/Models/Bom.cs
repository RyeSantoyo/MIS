using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Bom
{
    public decimal TransId { get; set; }

    public int? Clientid { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? MaterialCode2 { get; set; }

    public string? MaterialName2 { get; set; }

    public string? UoM { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? TotalCost { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? EffectiveDate { get; set; }

    public decimal? StandardQty { get; set; }
}
