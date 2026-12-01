using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewReceivingInventory
{
    public int Clientid { get; set; }

    public int? TransYear { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string? MaterialName { get; set; }

    public string? MaterialType { get; set; }

    public string? MaterialGroupName { get; set; }

    public decimal Recqty { get; set; }

    public decimal Prdqty { get; set; }

    public decimal Retqty { get; set; }

    public decimal? Balance { get; set; }

    public short? IsStock { get; set; }

    public decimal Recpcs { get; set; }

    public decimal Prdpcs { get; set; }

    public decimal Retpcs { get; set; }
}
