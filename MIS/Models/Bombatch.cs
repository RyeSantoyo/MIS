using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Bombatch
{
    public int Id { get; set; }

    public DateTime? ProductionDate { get; set; }

    public int? BatchNo { get; set; }

    public int? RecipeNo { get; set; }

    public string? Fcode { get; set; }

    public string? Fname { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? TotalQty { get; set; }

    public decimal? WasteQty { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }
}
