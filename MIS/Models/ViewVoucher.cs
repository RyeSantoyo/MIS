using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewVoucher
{
    public decimal VoucherId { get; set; }

    public int Clientid { get; set; }

    public DateTime? Cvdate { get; set; }

    public int Cvtype { get; set; }

    public decimal Cvno { get; set; }

    public string? Cvname { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public decimal? TotalAmount { get; set; }

    public short? IsCancel { get; set; }

    public short? IsLock { get; set; }

    public short? IsApproved { get; set; }

    public string? ApprovedBy { get; set; }

    public string? Remarks { get; set; }
}
