using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class QuotationDetails
{
    public int TransId { get; set; }

    public DateTime? Rfqdate { get; set; }

    public int? Rfqno { get; set; }

    public int? Clientid { get; set; }

    public DateTime? TransDate { get; set; }

    public int? QuoteYr { get; set; }

    public decimal? QuoteNo { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? UoM { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? NetPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? TotalCost { get; set; }

    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? ItemRemarks { get; set; }

    public short? ItemStatus { get; set; }

    public string? ItemNo { get; set; }

    public virtual Quotation? RfqnoNavigation { get; set; }
}
