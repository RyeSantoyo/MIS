using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewStation
{
    public int Clientid { get; set; }

    public int? TransYear { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? MaterialType { get; set; }

    public int? MaterialGroupId { get; set; }

    public string? MaterialGroupName { get; set; }

    public string? SalesUnit { get; set; }

    public decimal? Storeqty { get; set; }

    public decimal? Storepcs { get; set; }

    public decimal? Outqty { get; set; }

    public decimal? Outpcs { get; set; }

    public decimal? QtyWt { get; set; }

    public int? Storeid { get; set; }

    public string? Storename { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Wastepcs { get; set; }

    public decimal? Varqty { get; set; }

    public decimal? Varpcs { get; set; }

    public decimal? Totalpcs { get; set; }

    public decimal? Stationqty { get; set; }

    public decimal? Stationpcs { get; set; }

    public int? CustomerId { get; set; }

    public decimal? Bpdrqty { get; set; }

    public decimal? Bpdrpcs { get; set; }

    public decimal? Empqty { get; set; }

    public decimal? Emppcs { get; set; }

    public decimal? Begqty { get; set; }

    public decimal? Begpcs { get; set; }

    public decimal? Adjpcs { get; set; }

    public string? Classtype { get; set; }

    public decimal? Transinqty { get; set; }

    public decimal? Transinpcs { get; set; }

    public decimal? Transoutqty { get; set; }

    public decimal? Transoutpcs { get; set; }

    public short? LocationId { get; set; }

    public string? Location { get; set; }

    public string? ItemRemarks { get; set; }

    public DateTime? TransDate { get; set; }

    public decimal TransNo { get; set; }

    public string? Classification { get; set; }
}
