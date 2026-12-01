using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewMaterialInfo
{
    public int MaterialId { get; set; }

    public int Clientid { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string? MaterialName { get; set; }

    public string? MaterialSpecs { get; set; }

    public string MaterialType { get; set; } = null!;

    public int? MaterialGroupId { get; set; }

    public string MaterialGroupName { get; set; } = null!;

    public string? BaseUnit { get; set; }

    public string? SalesUnit { get; set; }

    public string? OrderUnit { get; set; }

    public short? VatableItem { get; set; }

    public short? IsBlock { get; set; }

    public decimal? StandardPrice { get; set; }

    public decimal? SellingPrice { get; set; }

    public decimal? MinLevel { get; set; }

    public decimal? MaxLevel { get; set; }

    public string? ShelfLife { get; set; }

    public string? PackType { get; set; }

    public string? Origin { get; set; }

    public string? MinOrder { get; set; }

    public string? SpassNo { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public short? IsStock { get; set; }

    public short? IsWt { get; set; }

    public byte[]? Photo { get; set; }

    public short? IsPurchaseItem { get; set; }

    public decimal? CostPrice { get; set; }

    public decimal? PurchasePrice { get; set; }

    public int? IsSpecial { get; set; }

    public string? StoreType { get; set; }

    public string? StationType { get; set; }

    public short? IsExpired { get; set; }

    public short? IsDinning { get; set; }
}
