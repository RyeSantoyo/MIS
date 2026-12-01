using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPostPayments
{
    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? Reference { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }
}
