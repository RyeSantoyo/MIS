using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewSalesOrder
{
    public DateTime? Sodate { get; set; }

    public int Clientid { get; set; }

    public decimal Sono { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public int? ShipToId { get; set; }

    public string? ShipToName { get; set; }

    public string? ShipToAddress { get; set; }

    public string? Pono { get; set; }

    public string? Podate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public DateTime? PricingDate { get; set; }

    public decimal? TotalQty { get; set; }

    public decimal? TotalValue { get; set; }

    public string? Remarks { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? UoM { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? TotalCost { get; set; }

    public int? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public string? PackSize { get; set; }

    public int? CreditTerms { get; set; }

    public string? PlateNo { get; set; }
}
