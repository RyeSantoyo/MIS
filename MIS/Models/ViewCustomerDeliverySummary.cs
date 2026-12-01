using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerDeliverySummary
{
    public int? Clientid { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public decimal? Pono { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? InvoiceType { get; set; }

    public decimal? Sono { get; set; }

    public decimal? QtyWt { get; set; }
}
