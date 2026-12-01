using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class PurchaseOrderDetails
{
    public decimal DetailsId { get; set; }

    public int? Clientid { get; set; }

    public string? Potype { get; set; }

    public DateTime? Podate { get; set; }

    public int? Poyr { get; set; }

    public decimal? Pono { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? MaterialCode { get; set; }

    public string? Description { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? PackSize { get; set; }

    public string? Pokey { get; set; }

    public string? ItemNo { get; set; }

    public decimal? ItemCost { get; set; }

    public short? IsConfirm { get; set; }

    public decimal? QtyConfirm { get; set; }

    public string? LineRemarks { get; set; }

    public virtual PurchaseOrder? PurchaseOrder { get; set; }
}
