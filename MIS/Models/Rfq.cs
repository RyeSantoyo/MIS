using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Rfq
{
    public int Id { get; set; }

    public decimal? Rfqno { get; set; }

    public DateTime? DateRequest { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public string? RequestBy { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public int? ItemNo { get; set; }

    public string? ItemDescription { get; set; }

    public string? ItemRemarks { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
