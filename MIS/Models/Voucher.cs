using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Voucher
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

    public string? BankName { get; set; }

    public string? CheckNo { get; set; }

    public string? CheckDate { get; set; }

    public string? AccountNo { get; set; }

    public string? Remarks { get; set; }

    public string? ReferenceNo { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public virtual Suppliers? Supplier { get; set; }
}
