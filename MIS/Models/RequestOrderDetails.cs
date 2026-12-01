using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class RequestOrderDetails
{
    public decimal TransId { get; set; }

    public DateOnly? Rodate { get; set; }

    public int? Royear { get; set; }

    public decimal? Rono { get; set; }

    public string? Title { get; set; }

    public string? Department { get; set; }

    public decimal? EndQty { get; set; }

    public string? EndUom { get; set; }

    public decimal? DailyConsumption { get; set; }

    public decimal? DaysToLast { get; set; }

    public string? DaysToDate { get; set; }

    public decimal? RequestQty { get; set; }

    public string? RequestUom { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? DaysLastOrder { get; set; }

    public string? DeliveryDate { get; set; }

    public string? ItemRemarks { get; set; }
}
