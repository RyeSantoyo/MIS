using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Bomsummary
{
    public int Id { get; set; }

    public DateTime? TransDate { get; set; }

    public int? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }
}
