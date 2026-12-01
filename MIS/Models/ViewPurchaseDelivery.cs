using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPurchaseDelivery
{
    public decimal? PurchaseId { get; set; }

    public int? Clientid { get; set; }

    public string? Potype { get; set; }

    public DateTime? Podate { get; set; }

    public int? Poyr { get; set; }

    public decimal? Pono { get; set; }

    public string? Pokey { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? OfficeAddress { get; set; }

    public string? City { get; set; }

    public string? PlantAddress { get; set; }

    public string? SupplierTin { get; set; }

    public string? AttentionTo { get; set; }

    public string? DeliverTo { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int? CreditTerms { get; set; }

    public string? Rsno { get; set; }

    public string? Rsdate { get; set; }

    public decimal? TotalDue { get; set; }

    public string? Remarks { get; set; }

    public short? IsComplete { get; set; }

    public string? RequestBy { get; set; }

    public string? ApprovedBy { get; set; }

    public string? Terms { get; set; }

    public string? Delivery { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? EditBy { get; set; }

    public string? Reference { get; set; }

    public decimal? DetailsId { get; set; }

    public string? OfficeTelNo { get; set; }

    public string? OfficeFaxNo { get; set; }

    public string? MaterialCode { get; set; }

    public string? Description { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? ItemNo { get; set; }

    public string? AccountName { get; set; }

    public string? AccountNo { get; set; }

    public string? BankName { get; set; }

    public decimal? ItemCost { get; set; }

    public short? Vatinclusive { get; set; }

    public decimal? VatexAmount { get; set; }

    public decimal? NetDue { get; set; }

    public string? MobileNo { get; set; }

    public string? ContactPerson { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? ToDeliver { get; set; }
}
