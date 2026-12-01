using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class VoucherDetails
{
    public decimal DetailsId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? Cvdate { get; set; }

    public int? Cvtype { get; set; }

    public decimal? Cvno { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? InvoiceDate { get; set; }

    public string? Reference { get; set; }

    public string? Description { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public string? Glno { get; set; }

    public string? Glaccount { get; set; }

    public string? Pokey { get; set; }

    public virtual Voucher? Voucher { get; set; }
}
