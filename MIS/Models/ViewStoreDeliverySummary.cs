using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewStoreDeliverySummary
{
    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? MaterialCode { get; set; }

    public decimal? TotalQty { get; set; }

    public string? MaterialName { get; set; }

    public string? MaterialType { get; set; }
}
