using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Syslogs
{
    public decimal Id { get; set; }

    public int? Clientid { get; set; }

    public string? Terminal { get; set; }

    public string? UserName { get; set; }

    public DateTime? TransDate { get; set; }

    public DateTime? TransTime { get; set; }

    public string? Modules { get; set; }

    public string? FormName { get; set; }

    public string? ActionTaken { get; set; }

    public string? Version { get; set; }

    public DateTime? CreatedDate { get; set; }
}
