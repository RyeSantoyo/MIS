using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class VoucherPayments
{
    public decimal PaymentId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? Cvdate { get; set; }

    public int? Cvtype { get; set; }

    public decimal? Cvno { get; set; }

    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? AccountNo { get; set; }

    public string? BankName { get; set; }

    public DateTime? CheckDate { get; set; }

    public decimal? CheckNo { get; set; }

    public decimal? CheckAmount { get; set; }

    public short? IsPosted { get; set; }

    public decimal? Interest { get; set; }

    public decimal? OpenBalance { get; set; }

    public decimal? Credit { get; set; }

    public decimal? Balance { get; set; }

    public string? Reference { get; set; }

    public virtual Voucher? Voucher { get; set; }
}
