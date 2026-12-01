using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Quotation
{
    public int TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? Rfqdate { get; set; }

    public int Rfqno { get; set; }

    public DateTime? TransDate { get; set; }

    public int? QuoteYr { get; set; }

    public int? QuoteNo { get; set; }

    public string? QuoteId { get; set; }

    public decimal CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public string? TelNo { get; set; }

    public string? Attention { get; set; }

    public int? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public string? LeadTime { get; set; }

    public string? PaymentTerms { get; set; }

    public string? Delivery { get; set; }

    public string? Validity { get; set; }

    public string? Price { get; set; }

    public string? Remarks { get; set; }

    public string? RequestBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? Status { get; set; }

    public short? IsQuote { get; set; }

    public short? IsRfq { get; set; }

    public short? IsWin { get; set; }

    public decimal? NetAmount { get; set; }

    public string? Reference { get; set; }

    public virtual CustomerInfo Cust { get; set; } = null!;
}
