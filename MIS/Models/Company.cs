using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Company
{
    public int CompanyId { get; set; }

    public string CompanyCode { get; set; } = null!;

    public string CompanyName { get; set; } = null!;
}
