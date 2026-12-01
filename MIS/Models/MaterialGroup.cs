using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class MaterialGroup
{
    public int MaterialGroupId { get; set; }

    public int? Clientid { get; set; }

    public string? MaterialGroupCode { get; set; }

    public string? MaterialGroupName { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
