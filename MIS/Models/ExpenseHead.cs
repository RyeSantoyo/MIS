using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ExpenseHead
{
    public int ExpenseId { get; set; }

    public string ExpenseNo { get; set; } = null!;

    public string? Drno { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int? ExpenseYear { get; set; }

    public string? ExpenseMonth { get; set; }

    public int? ExpenseSeries { get; set; }

    public DateTime? ExpenseDate { get; set; }

    public int? CompanyId { get; set; }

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

    public int? BankAccountId { get; set; }

    public string? EditBy { get; set; }

    public string? EditDate { get; set; }

    public string? Notes { get; set; }

    public virtual CostCenter? CostCenterNavigation { get; set; }

    public virtual Suppliers? Supplier { get; set; }
}
