using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class PurchaseOrder
{
    public decimal PurchaseId { get; set; }

    public int Clientid { get; set; }

    public string? Potype { get; set; }

    public DateTime? Podate { get; set; }

    public int Poyr { get; set; }

    public decimal Pono { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? SupplierAddress { get; set; }

    public string? AttentionTo { get; set; }

    public string? DeliverTo { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int? CreditTerms { get; set; }

    public int? QuoteYr { get; set; }

    public decimal? QuoteNo { get; set; }

    public string? Rsno { get; set; }

    public string? Rsdate { get; set; }

    public decimal? TotalDue { get; set; }

    public string? Remarks { get; set; }

    public string? Terms { get; set; }

    public string? Delivery { get; set; }

    public short? IsComplete { get; set; }

    public string? RequestBy { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? EditBy { get; set; }

    public string? Pokey { get; set; }

    public string? Reference { get; set; }

    public short? Vatinclusive { get; set; }

    public decimal? VatexAmount { get; set; }

    public decimal? NetDue { get; set; }

    public string? ConfirmBy { get; set; }

    public DateTime? ConfirmDate { get; set; }

    public int? Royr { get; set; }

    public decimal? Rono { get; set; }

    public virtual Suppliers? Supplier { get; set; }
}
