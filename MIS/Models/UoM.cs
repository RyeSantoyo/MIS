using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class UoM
{
    public int UnitId { get; set; }

    public int? Clientid { get; set; }

    public string? UnitCode { get; set; }

    public string UnitName { get; set; } = null!;

    public decimal? UnitValue { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
