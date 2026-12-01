using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class RequestOrder
{
    public decimal Id { get; set; }

    public DateTime? Rodate { get; set; }

    public int Royear { get; set; }

    public decimal Rono { get; set; }

    public string? Reference { get; set; }

    public short? RequestId { get; set; }

    public string? RequestTo { get; set; }

    public short? RequestFrom { get; set; }

    public string? Title { get; set; }

    public string? Department { get; set; }

    public int? CustId { get; set; }

    public DateOnly? DateNeeded { get; set; }

    public string? RequestBy { get; set; }

    public string? ApprovedBy { get; set; }

    public string? Remarks { get; set; }

    public short? IsValidated { get; set; }

    public string? ValidatedBy { get; set; }

    public DateTime? DateValidated { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? EditDate { get; set; }

    public string? EditBy { get; set; }
}
