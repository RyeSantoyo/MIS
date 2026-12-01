using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class TempBankStatement
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public DateTime? TransDate { get; set; }

    public decimal? OpeningBal { get; set; }

    public decimal? Interest { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public decimal? Balance { get; set; }

    public string? Reference { get; set; }

    public string? Glno { get; set; }

    public string? Glaccount { get; set; }
}
