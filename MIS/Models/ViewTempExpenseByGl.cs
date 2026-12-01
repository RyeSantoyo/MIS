using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewTempExpenseByGl
{
    public int? UserId { get; set; }

    public string? Glno { get; set; }

    public string? Glaccount { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public string? GlgroupNo { get; set; }

    public string? GlgroupDesc { get; set; }
}
