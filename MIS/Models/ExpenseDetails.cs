using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ExpenseDetails
{
    public int Id { get; set; }

    public int? ExpenseId { get; set; }

    public DateTime? ExpenseDate { get; set; }

    public string ExpenseNo { get; set; } = null!;

    public string? ExpenseType { get; set; }

    public int? LineNumber { get; set; }

    public string? Remarks { get; set; }

    public DateTime? ActualDateFrom { get; set; }

    public DateTime? ActualDateTo { get; set; }

    public string? Drno { get; set; }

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

    public short? IsVat { get; set; }

    public virtual ExpenseHead ExpenseNoNavigation { get; set; } = null!;
}
