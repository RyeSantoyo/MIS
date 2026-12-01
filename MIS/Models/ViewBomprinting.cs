using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewBomprinting
{
    public DateTime? ProductionDate { get; set; }

    public int? BatchNo { get; set; }

    public string? Fcode { get; set; }

    public string? MaterialName { get; set; }

    public int? RecipeNo { get; set; }
}
