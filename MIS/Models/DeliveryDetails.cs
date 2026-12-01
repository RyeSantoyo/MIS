using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class DeliveryDetails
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

    public string? PackSize { get; set; }

    public string? Unit2 { get; set; }

    public decimal? UnitValue { get; set; }

    public decimal? InPcs { get; set; }

    public decimal? QtyWt { get; set; }

    public int? TransYear { get; set; }

    public string? ItemNo { get; set; }

    public string? BatchNo { get; set; }

    public int? UserId { get; set; }

    public int? Sono { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual CustomerPo? CustomerPo { get; set; }
}
