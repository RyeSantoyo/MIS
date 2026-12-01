using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class MaterialType
{
    public int MaterialTypeId { get; set; }

    public int? Clientid { get; set; }

    public string? MaterialTypeCode { get; set; }

    public string? MaterialTypeName { get; set; }

    public string? Createdby { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
