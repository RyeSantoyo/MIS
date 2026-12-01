using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewTempInventory
{
    public int Id { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? Unit1 { get; set; }

    public string? Unit2 { get; set; }

    public string? MaterialType { get; set; }

    public int? MaterialGroupId { get; set; }

    public string? MaterialGroupName { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? Prdqty { get; set; }

    public decimal? Prdpcs { get; set; }

    public decimal? Retqty { get; set; }

    public decimal? Retpcs { get; set; }

    public decimal? Outqty { get; set; }

    public decimal? Outpcs { get; set; }

    public decimal? Rejqty { get; set; }

    public decimal? Rejpcs { get; set; }

    public decimal? Adjqty { get; set; }

    public decimal? Adjpcs { get; set; }

    public int? UserId { get; set; }

    public decimal? Soldpcs { get; set; }

    public decimal? Soldqty { get; set; }

    public string? BaseUnit { get; set; }

    public string? SalesUnit { get; set; }

    public decimal? Balancepcs { get; set; }

    public decimal? Actualpcs { get; set; }

    public decimal? Variancepcs { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Wastepcs { get; set; }

    public decimal? Bpdrqty { get; set; }

    public decimal? Bpdrpcs { get; set; }

    public decimal? Empqty { get; set; }

    public decimal? Emppcs { get; set; }

    public decimal? Begpcs { get; set; }
}
