using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerPaymentLedger
{
    public int Clientid { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public decimal InvoiceNo { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? NetAmount { get; set; }

    public decimal? VatAmount { get; set; }

    public decimal? TotalDue { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal Adjustment { get; set; }

    public decimal Ewt { get; set; }

    public decimal? Balance { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? Reference { get; set; }
}
