using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPurchaseMonitoring
{
    public int Clientid { get; set; }

    public DateTime? Podate { get; set; }

    public int Poyr { get; set; }

    public decimal Pono { get; set; }

    public string? Pokey { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? ItemNo { get; set; }

    public string? MaterialCode { get; set; }

    public string? Description { get; set; }

    public decimal? Qty { get; set; }

    public decimal? DetailsId { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? ToDeliver { get; set; }

    public short? IsComplete { get; set; }

    public decimal PurchaseId { get; set; }
}
