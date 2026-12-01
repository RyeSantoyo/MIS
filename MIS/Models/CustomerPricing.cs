using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerPricing
{
    public decimal TransId { get; set; }

    public int? Clientid { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerAddress { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? MaterialSpecs { get; set; }

    public string? SalesUnit { get; set; }

    public decimal? SellingPrice { get; set; }

    public DateTime? Validity { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
