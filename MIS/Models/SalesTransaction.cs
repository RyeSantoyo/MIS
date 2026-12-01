using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class SalesTransaction
{
    public decimal TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public decimal InvoiceNo { get; set; }

    public decimal CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal? TotalQty { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? TotalCost { get; set; }

    public decimal? Discounts1 { get; set; }

    public decimal? Discounts2 { get; set; }

    public decimal? Gross1 { get; set; }

    public decimal? Gross2 { get; set; }

    public decimal? NetAmount { get; set; }

    public decimal? VatAmount { get; set; }

    public string? Remarks { get; set; }

    public short? IsCancel { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
