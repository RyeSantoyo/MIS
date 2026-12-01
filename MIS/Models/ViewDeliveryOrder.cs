using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewDeliveryOrder
{
    public DateTime? InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public decimal InvoiceNo { get; set; }

    public decimal? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal? Sono { get; set; }

    public decimal? Pono { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public string? PackSize { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? InPcs { get; set; }

    public decimal? QtyWt { get; set; }

    public decimal? QtyWtStore { get; set; }

    public decimal DetailsId { get; set; }
}
