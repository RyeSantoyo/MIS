using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerOrderDetails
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

    public string? LineRemarks { get; set; }

    public decimal? InPcs { get; set; }

    public decimal? QtyWt { get; set; }

    public int? TransYear { get; set; }

    public string? ItemNo { get; set; }

    public string? BatchNo { get; set; }

    public decimal? RetQty { get; set; }

    public decimal? RetUnit { get; set; }

    public decimal? RetPcs { get; set; }

    public int? LocationId { get; set; }

    public string? LocationName { get; set; }

    public DateTime? ExpDate { get; set; }

    public virtual CustomerOrder? CustomerOrder { get; set; }

    public virtual MaterialInfo? MaterialInfo { get; set; }
}
