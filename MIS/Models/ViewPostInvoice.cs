using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPostInvoice
{
    public int Id { get; set; }

    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? CheckNo { get; set; }

    public string? OfficeAddress { get; set; }

    public int? Terms { get; set; }

    public DateTime? Podate { get; set; }

    public int? Poyr { get; set; }

    public int? Pono { get; set; }

    public string? Pokey { get; set; }

    public decimal? Poamount { get; set; }

    public DateTime? Sidate { get; set; }

    public decimal? Sino { get; set; }

    public decimal? Siamount { get; set; }

    public decimal? Vatamount { get; set; }

    public short? IsVat { get; set; }

    public decimal? TotalSales { get; set; }

    public DateTime? CounteredDate { get; set; }

    public DateTime? DueDate { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? SupplierTin { get; set; }

    public decimal? Ewt { get; set; }

    public short? IsEwt { get; set; }

    public decimal? NetPayable { get; set; }

    public decimal? Adjustment { get; set; }

    public decimal? PaidAmount { get; set; }

    public DateTime? PaidDate { get; set; }

    public string? PaymentMode { get; set; }

    public string? BankName { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Balance { get; set; }
}
