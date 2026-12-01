using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class MaterialMeasurement
{
    public int Id { get; set; }

    public int? Clientid { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty1 { get; set; }

    public string? Uom1 { get; set; }

    public decimal? Qty2 { get; set; }

    public string? Uom2 { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
