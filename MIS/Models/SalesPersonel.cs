using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class SalesPersonel
{
    public int SalesId { get; set; }

    public int? Clientid { get; set; }

    public string? SalesName { get; set; }

    public string? Address { get; set; }

    public string? TelNo { get; set; }

    public string? MobileNo { get; set; }

    public string? SalesType { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
