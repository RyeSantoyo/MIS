using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerOrderDetails
{
    public decimal? TransId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string? InvoiceType { get; set; }

    public decimal? InvoiceNo { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? TradeName { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? DeliveryAddress { get; set; }

    public int? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public decimal? Pono { get; set; }

    public decimal? Sono { get; set; }

    public decimal? CreditTerms { get; set; }

    public string? ReferenceNo { get; set; }

    public decimal? TotalWt { get; set; }

    public decimal? TotalQty { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? Discounts1 { get; set; }

    public decimal? Discounts2 { get; set; }

    public decimal? Gross1 { get; set; }

    public decimal? Gross2 { get; set; }

    public decimal? NetAmount { get; set; }

    public decimal? VatAmount { get; set; }

    public decimal? Adjustment { get; set; }

    public decimal? TotalDue { get; set; }

    public short? Vattype { get; set; }

    public string? Remarks { get; set; }

    public short? IsCancel { get; set; }

    public short? IsPaid { get; set; }

    public DateTime? DueDate { get; set; }

    public string? CustomerCode { get; set; }

    public string? PlateNo { get; set; }

    public string? PaymentRemarks { get; set; }

    public decimal? Adjustment2 { get; set; }

    public decimal? Ewt { get; set; }

    public decimal? Balance { get; set; }

    public string? QuoteNo { get; set; }

    public string? BusinessStyle { get; set; }

    public string? Vatno { get; set; }

    public int? Terms { get; set; }

    public string? ItemNo { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? TotalCost { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public decimal? InPcs { get; set; }

    public string? PackSize { get; set; }

    public decimal? DetailsId { get; set; }

    public DateTime? DateCountered { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? LineRemarks { get; set; }

    public decimal? QtyWt { get; set; }

    public int? TransYear { get; set; }

    public string? BatchNo { get; set; }

    public string? MaterialType { get; set; }

    public int? MaterialGroupId { get; set; }

    public decimal? OrderQty { get; set; }

    public string? OrderUnit { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? PreparedBy { get; set; }

    public string? DispatchedBy { get; set; }

    public string? DriverName { get; set; }

    public string? BaseUnit { get; set; }

    public string? SalesUnit { get; set; }

    public short? IsWt { get; set; }
}
