using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class DeliveryAddress
{
    public int DelId { get; set; }

    public int? Clientid { get; set; }

    public int? Custid { get; set; }

    public string? DeliveryAddress1 { get; set; }
}
