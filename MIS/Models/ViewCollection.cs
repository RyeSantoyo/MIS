using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCollection
{
    public int Clientid { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? TradeName { get; set; }

    public string? PaymentType { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string DocType { get; set; } = null!;

    public string Reference { get; set; } = null!;

    public string? BankName { get; set; }

    public string? BankBranch { get; set; }

    public string? CheckDate { get; set; }

    public string? CheckNo { get; set; }

    public decimal? CheckAmount { get; set; }

    public string? Remarks { get; set; }

    public decimal? TotalDue { get; set; }

    public decimal? Totalamountpaid { get; set; }

    public decimal? TotalTax { get; set; }

    public decimal? TotalAdjustment { get; set; }

    public decimal? TotalBalance { get; set; }

    public decimal TransId { get; set; }

    public string? CollectedBy { get; set; }

    public string? CollectedDate { get; set; }
}
