using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewRunningInventoryByLocationBatch
{
    public int Clientid { get; set; }

    public int? TransYear { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string MaterialType { get; set; } = null!;

    public string MaterialGroupName { get; set; } = null!;

    public decimal? Recqty { get; set; }

    public decimal? Prdqty { get; set; }

    public decimal? Retqty { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? Prdpcs { get; set; }

    public decimal? Retpcs { get; set; }

    public decimal SoldQty { get; set; }

    public decimal SolInPcs { get; set; }

    public decimal? Balance { get; set; }

    public decimal? BalancePcs { get; set; }

    public decimal? Outqty { get; set; }

    public decimal? Outpcs { get; set; }

    public decimal? Rejpcs { get; set; }

    public decimal? Adjpcs { get; set; }

    public decimal? QtyWt { get; set; }

    public decimal? SoldQtyWt { get; set; }

    public string? SalesUnit { get; set; }

    public decimal? MinLevel { get; set; }

    public decimal? MaxLevel { get; set; }

    public decimal? Storeqty { get; set; }

    public decimal? Storepcs { get; set; }

    public short? LocationId { get; set; }

    public string? Location { get; set; }

    public string? BaseUnit { get; set; }

    public string? OrderUnit { get; set; }

    public decimal? Rejqty { get; set; }

    public decimal? Adjqty { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Wastepcs { get; set; }

    public decimal? Varqty { get; set; }

    public decimal? Varpcs { get; set; }

    public decimal? Totalpcs { get; set; }

    public string? BatchNo { get; set; }

    public DateTime? ExpDate { get; set; }
}
