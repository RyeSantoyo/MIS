using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewMonthlySales
{
    public int? SalesYear { get; set; }

    public int? SalesMonth { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public decimal? SalesPos { get; set; }
}
