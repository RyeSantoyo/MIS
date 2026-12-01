using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class SalesOrder
{
    public int TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? Sodate { get; set; }

    public decimal Sono { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public int? ShipToId { get; set; }

    public string? ShipToName { get; set; }

    public string? ShipToAddress { get; set; }

    public int? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public string? Pono { get; set; }

    public string? Podate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public DateTime? PricingDate { get; set; }

    public decimal? TotalQty { get; set; }

    public decimal? TotalValue { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? PlateNo { get; set; }

    public virtual CustomerInfo? Cust { get; set; }
}
