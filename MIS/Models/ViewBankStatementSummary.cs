using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewBankStatementSummary
{
    public int? Clientid { get; set; }

    public string? AccountNo { get; set; }

    public string? BankName { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Interest { get; set; }

    public decimal? OpenBalance { get; set; }

    public decimal? Credit { get; set; }
}
