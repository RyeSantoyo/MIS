using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CreditTerms
{
    public int TermId { get; set; }

    public int? TermDays { get; set; }

    public string? TermDesc { get; set; }
}
