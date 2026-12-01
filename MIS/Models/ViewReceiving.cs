using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewReceiving
{
    public decimal Transid { get; set; }

    public int Clientid { get; set; }

    public DateTime? TransDate { get; set; }

    public decimal TransNo { get; set; }

    public string TransType { get; set; } = null!;

    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? Pokey { get; set; }

    public string? DeliveryNote { get; set; }

    public string? Remarks { get; set; }

    public string? ReceivedBy { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Poqty { get; set; }

    public decimal? Poprice { get; set; }

    public decimal? Poamount { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Prdqty { get; set; }

    public decimal? Retqty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitValue { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? UnitAmount { get; set; }

    public string? BatchNo { get; set; }

    public DateTime? LotNo { get; set; }

    public DateTime? ExpDate { get; set; }

    public string? ItemRemarks { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? Prdpcs { get; set; }

    public decimal? Retpcs { get; set; }

    public string? ReferenceNo { get; set; }

    public decimal? Outqty { get; set; }

    public decimal? Rejqty { get; set; }

    public decimal? Adjqty { get; set; }

    public decimal? Outpcs { get; set; }

    public decimal? Rejpcs { get; set; }

    public decimal? Adjpcs { get; set; }

    public decimal? QtyWt { get; set; }

    public short? LocationId { get; set; }

    public string? Location { get; set; }

    public short? NewLocationId { get; set; }

    public string? NewLocation { get; set; }

    public string? PackSize { get; set; }

    public string? PreparedBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public decimal? Storeqty { get; set; }

    public decimal? Storepcs { get; set; }

    public int? Storeid { get; set; }

    public string? Storename { get; set; }

    public short? TransIndex { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Wastepcs { get; set; }

    public decimal? Varqty { get; set; }

    public decimal? Varpcs { get; set; }

    public decimal? Totalpcs { get; set; }

    public short? IsPosted { get; set; }

    public string? BaseUnit { get; set; }

    public string? SalesUnit { get; set; }

    public string? OrderUnit { get; set; }

    public int? TransYear { get; set; }

    public decimal? Totalwt { get; set; }

    public string? DeliveryPersonel { get; set; }

    public string? MaterialGroupName { get; set; }

    public string? MaterialType { get; set; }

    public decimal? MinLevel { get; set; }

    public decimal? MaxLevel { get; set; }

    public string ClassType { get; set; } = null!;

    public string? Expr1 { get; set; }

    public short? IsMm { get; set; }

    public DateTime? Mmdate { get; set; }
}
