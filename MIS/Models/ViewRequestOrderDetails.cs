using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewRequestOrderDetails
{
    public decimal Id { get; set; }

    public DateTime? Rodate { get; set; }

    public int Royear { get; set; }

    public decimal Rono { get; set; }

    public string? Reference { get; set; }

    public short? RequestId { get; set; }

    public string? RequestTo { get; set; }

    public string? Title { get; set; }

    public string? Department { get; set; }

    public DateOnly? DateNeeded { get; set; }

    public string? RequestBy { get; set; }

    public string? ApprovedBy { get; set; }

    public string? Remarks { get; set; }

    public short? IsValidated { get; set; }

    public string? ValidatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public decimal? TransId { get; set; }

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

    public DateTime? DateValidated { get; set; }

    public short? RequestFrom { get; set; }
}
