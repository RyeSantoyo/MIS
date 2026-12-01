using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewStoreRunningInventory
{
    public int Clientid { get; set; }

    public int? TransYear { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Prdqty { get; set; }

    public decimal? Retqty { get; set; }

    public decimal? Outqty { get; set; }

    public decimal? Rejqty { get; set; }

    public decimal? Adjqty { get; set; }

    public decimal? Storeqty { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Varqty { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? Prdpcs { get; set; }

    public decimal? Retpcs { get; set; }

    public decimal? Outpcs { get; set; }

    public decimal? Rejpcs { get; set; }

    public decimal? Adjpcs { get; set; }

    public decimal? Storepcs { get; set; }

    public decimal? Wastepcs { get; set; }

    public decimal? Varpcs { get; set; }

    public decimal? QtyWt { get; set; }

    public short? LocationId { get; set; }

    public string? MaterialType { get; set; }

    public int? MaterialGroupId { get; set; }

    public string? MaterialGroupName { get; set; }

    public decimal? Balance { get; set; }

    public string? SalesUnit { get; set; }

    public decimal? Totalpcs { get; set; }

    public decimal? Begpcs { get; set; }

    public decimal? Begqty { get; set; }

    public decimal? StatioQty { get; set; }

    public decimal? StationPcs { get; set; }

    public string? StationType { get; set; }

    public decimal? Transinqty { get; set; }

    public decimal? Transinpcs { get; set; }

    public decimal? Transoutqty { get; set; }

    public decimal? Transoutpcs { get; set; }

    public decimal? Stransinqty { get; set; }

    public decimal? Stransinpcs { get; set; }

    public decimal? Stransoutqty { get; set; }

    public decimal? Stransoutpcs { get; set; }

    public short? IsBlock { get; set; }

    public decimal? Stadjqty { get; set; }

    public decimal? Stadjpcs { get; set; }

    public decimal? ConsumeQty { get; set; }

    public decimal? ConsumePcs { get; set; }

    public short IsDinning { get; set; }
}
