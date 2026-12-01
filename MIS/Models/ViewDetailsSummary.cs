using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewDetailsSummary
{
    public DateTime? InvoiceDate { get; set; }

    public int? Sono { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public decimal? InPcs { get; set; }

    public decimal? QtyWt { get; set; }

    public string? BatchNo { get; set; }

    public decimal? UnitCost { get; set; }

    public string? Unit { get; set; }

    public string? Unit2 { get; set; }
}
