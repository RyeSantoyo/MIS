using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Collection
{
    public decimal TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string DocType { get; set; } = null!;

    public string Reference { get; set; } = null!;

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? PaymentType { get; set; }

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

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? CollectedBy { get; set; }

    public string? CollectedDate { get; set; }

    public virtual CustomerInfo? Cust { get; set; }
}
