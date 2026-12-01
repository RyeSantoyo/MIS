using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Glaccounts
{
    public decimal Glid { get; set; }

    public int Clientid { get; set; }

    public string Glno { get; set; } = null!;

    public string? Glaccount { get; set; }

    public string? Gltype { get; set; }

    public string? GlgroupNo { get; set; }

    public string? GlgroupDesc { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
