using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerOrder
{
    public decimal TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public decimal InvoiceNo { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public string? QuoteNo { get; set; }

    public decimal? Pono { get; set; }

    public decimal? Sono { get; set; }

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

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? PlateNo { get; set; }

    public string? PaymentRemarks { get; set; }

    public string? BusinessStyle { get; set; }

    public DateTime? DateCountered { get; set; }

    public decimal? TotalDue { get; set; }

    public short? Vattype { get; set; }

    public string? PreparedBy { get; set; }

    public string? DispatchedBy { get; set; }

    public string? DriverName { get; set; }

    public virtual CustomerInfo? Customer { get; set; }
}
