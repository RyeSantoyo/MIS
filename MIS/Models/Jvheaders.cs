using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Jvheaders
{
    public int Id { get; set; }

    public string Jvno { get; set; } = null!;

    public string? RefNo { get; set; }

    public DateTime? Jvdate { get; set; }

    public decimal? TotDebit { get; set; }

    public decimal? TotCredit { get; set; }

    public string? Particulars { get; set; }

    public string? PreparedBy { get; set; }

    public int? SupplierId { get; set; }

    public bool IsNewAccount { get; set; }
}
