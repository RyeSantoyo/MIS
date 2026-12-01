using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerGroup
{
    public int CustomerGroupId { get; set; }

    public int? Clientid { get; set; }

    public string? GroupName { get; set; }
}
