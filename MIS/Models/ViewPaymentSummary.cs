using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPaymentSummary
{
    public int? Clientid { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public string? Pokey { get; set; }
}
