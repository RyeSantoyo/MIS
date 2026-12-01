using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class BranchRequestDetails
{
    public decimal DetailsId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? Rodate { get; set; }

    public int? Rono { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? UnitAmount { get; set; }

    public string? PackSize { get; set; }

    public virtual BranchRequest? BranchRequest { get; set; }

    public virtual CustomerInfo? Cust { get; set; }
}
