using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Accounts
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string Account { get; set; } = null!;

    public string? Remarks { get; set; }

    public bool IsNewAccount { get; set; }

    public decimal? Ewt { get; set; }
}
