using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Glgroup
{
    public int Glid { get; set; }

    public int? Clientid { get; set; }

    public string GlgroupNo { get; set; } = null!;

    public string? GlgroupDesc { get; set; }
}
