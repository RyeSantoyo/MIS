using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ExpenseAccount
{
    public int Id { get; set; }

    public int? ExpenseId { get; set; }

    public string? ExpenseNo { get; set; }

    public int? LineNumber { get; set; }

    public string? Account { get; set; }

    public string? AccountGroup { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public decimal? Balance { get; set; }

    public string? Ewt { get; set; }

    public decimal? Persent { get; set; }

    public decimal? Gross { get; set; }
}
