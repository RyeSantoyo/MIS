using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class SystemVersion
{
    public int Id { get; set; }

    public string? Modules { get; set; }

    public string? V1 { get; set; }

    public string? V2 { get; set; }

    public string? V3 { get; set; }

    public int? NumRows { get; set; }

    public int? FiscalYear { get; set; }
}
