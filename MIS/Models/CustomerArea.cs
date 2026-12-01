using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerArea
{
    public int CustomerAreaId { get; set; }

    public int? Clientid { get; set; }

    public string? AreaName { get; set; }
}
