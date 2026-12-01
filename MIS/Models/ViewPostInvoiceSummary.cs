using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPostInvoiceSummary
{
    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? SupplierTin { get; set; }

    public string? Pokey { get; set; }

    public int? Poyr { get; set; }

    public int? Pono { get; set; }

    public DateTime? Sidate { get; set; }

    public decimal? Siamount { get; set; }

    public decimal? Vatamount { get; set; }

    public decimal? TotalSales { get; set; }

    public decimal? NetPayable { get; set; }

    public decimal? Sino { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Balance { get; set; }
}
