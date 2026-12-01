using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Jvdetails
{
    public int Id { get; set; }

    public string Jvno { get; set; } = null!;

    public int Line { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }
}
