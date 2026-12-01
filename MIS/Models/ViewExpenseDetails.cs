using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewExpenseDetails
{
    public int ExpenseId { get; set; }

    public string? ExpenseNo { get; set; }

    public string? Drno { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public DateTime? ExpenseDate { get; set; }

    public int? Clientid { get; set; }

    public decimal? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? CostCenter { get; set; }

    public string? BankName { get; set; }

    public string? ChequeNo { get; set; }

    public DateTime? ChequeDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? ApprovedBy { get; set; }

    public string? PreparedBy { get; set; }

    public string? CheckedBy { get; set; }

    public string? AuditedBy { get; set; }

    public string? RecordedBy { get; set; }

    public string? PostedBy { get; set; }

    public string? PayeeName { get; set; }

    public decimal? TotalDebit { get; set; }

    public decimal? TotalCredit { get; set; }

    public string? UserId { get; set; }

    public short? IsWithOr { get; set; }

    public bool? Tag1 { get; set; }

    public string? ExpenseType { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int Id { get; set; }

    public int? LineNumber { get; set; }

    public string? Remarks { get; set; }

    public DateTime? ActualDateFrom { get; set; }

    public DateTime? ActualDateTo { get; set; }

    public string? Account { get; set; }

    public string? InvoiceNo { get; set; }

    public string? Orprno { get; set; }

    public DateTime? Orprdate { get; set; }

    public string? Pono { get; set; }

    public int? Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? Amount { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public decimal? NetAmount { get; set; }

    public short? TaxLiable { get; set; }

    public string? SupplierTin { get; set; }

    public int? BankAccountId { get; set; }

    public short? IsVat { get; set; }

    public int? ExpenseYear { get; set; }

    public string? ExpenseMonth { get; set; }

    public int? ExpenseSeries { get; set; }

    public string? OfficeAddress { get; set; }

    public decimal? CreditTerms { get; set; }

    public decimal? CreditLimit { get; set; }

    public string? Notes { get; set; }
}
