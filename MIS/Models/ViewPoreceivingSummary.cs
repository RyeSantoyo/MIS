using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewPoreceivingSummary
{
    public int Clientid { get; set; }

    public int? TransYear { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Prdqty { get; set; }

    public decimal? Retqty { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? Prdpcs { get; set; }

    public decimal? Retpcs { get; set; }

    public decimal? Outqty { get; set; }

    public string? Pokey { get; set; }

    public string TransType { get; set; } = null!;
}
