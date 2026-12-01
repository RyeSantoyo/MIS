using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewVoucherPaymentSummary
{
    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? Pokey { get; set; }

    public string? Reference { get; set; }
}
