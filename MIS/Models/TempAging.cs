using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class TempAging
{
    public decimal TransId { get; set; }

    public int? Clientid { get; set; }

    public string? Terminal { get; set; }

    public string? Customername { get; set; }

    public int? Terms { get; set; }

    public decimal? Openamount { get; set; }

    public decimal? Currentamount { get; set; }

    public decimal? Day7 { get; set; }

    public decimal? Day15 { get; set; }

    public decimal? Day30 { get; set; }

    public decimal? Day45 { get; set; }

    public decimal? Day60 { get; set; }

    public decimal? Over60 { get; set; }

    public decimal? Over90 { get; set; }
}
