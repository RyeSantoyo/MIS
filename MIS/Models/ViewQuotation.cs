using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewQuotation
{
    public int? TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? TransDate { get; set; }

    public int? QuoteYr { get; set; }

    public int? QuoteNo { get; set; }

    public decimal CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public string? TelNo { get; set; }

    public string? Attention { get; set; }

    public int? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public string? Delivery { get; set; }

    public string? Price { get; set; }

    public string? LeadTime { get; set; }

    public string? PaymentTerms { get; set; }

    public string? Validity { get; set; }

    public string? Remarks { get; set; }

    public string? QuoteId { get; set; }

    public decimal? NetAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public DateTime? Rfqdate { get; set; }

    public int Rfqno { get; set; }

    public string? RequestBy { get; set; }

    public string? Status { get; set; }

    public short? IsQuote { get; set; }

    public short? IsRfq { get; set; }

    public string? Reference { get; set; }

    public string? ContactPerson { get; set; }

    public string? Designation { get; set; }

    public string? MobileNo { get; set; }

    public string? Email { get; set; }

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

    public short? IsWin { get; set; }

    public string? ItemNo { get; set; }
}
