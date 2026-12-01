using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Parameters
{
    public int Id { get; set; }

    public string? ApprovedBy { get; set; }

    public string? PreparedBy { get; set; }

    public string? CheckedBy { get; set; }

    public string? VerifiedBy { get; set; }

    public string? AuditedBy { get; set; }

    public string? RecordedBy { get; set; }

    public string? PostedBy { get; set; }

    public int? NumRows { get; set; }
}
