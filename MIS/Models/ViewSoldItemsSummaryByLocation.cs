using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewSoldItemsSummaryByLocation
{
    public int? Clientid { get; set; }

    public int? TransYear { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Soldqty { get; set; }

    public decimal? InPcs { get; set; }

    public decimal? QtyWt { get; set; }

    public string? BatchNo { get; set; }

    public int? LocationId { get; set; }
}
