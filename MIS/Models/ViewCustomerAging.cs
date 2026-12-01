using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerAging
{
    public decimal TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public decimal InvoiceNo { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? TradeName { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public string? Pono { get; set; }

    public string? Sono { get; set; }

    public decimal? CreditTerms { get; set; }

    public string? ReferenceNo { get; set; }

    public decimal? TotalWt { get; set; }

    public decimal? TotalQty { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? TotalCost { get; set; }

    public decimal? Discounts1 { get; set; }

    public decimal? Discounts2 { get; set; }

    public decimal? Gross1 { get; set; }

    public decimal? Gross2 { get; set; }

    public decimal? NetAmount { get; set; }

    public decimal? VatAmount { get; set; }

    public decimal? Adjustment { get; set; }

    public string? Remarks { get; set; }

    public short? IsCancel { get; set; }

    public short? IsPaid { get; set; }

    public DateTime? DueDate { get; set; }

    public string? CustomerCode { get; set; }

    public decimal? AmountPaid { get; set; }

    public decimal? Balance { get; set; }

    public int? Days { get; set; }
}
