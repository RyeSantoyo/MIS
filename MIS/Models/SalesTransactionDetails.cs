using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class SalesTransactionDetails
{
    public decimal DetailsId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string? InvoiceType { get; set; }

    public decimal? InvoiceNo { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? TotalCost { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? TransYear { get; set; }

    public int? LocationId { get; set; }

    public string? LocationName { get; set; }
}
