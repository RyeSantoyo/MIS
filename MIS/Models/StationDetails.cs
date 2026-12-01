using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class StationDetails
{
    public decimal Transid { get; set; }

    public int Clientid { get; set; }

    public int? TransYear { get; set; }

    public decimal TransNo { get; set; }

    public string TransType { get; set; } = null!;

    public short? TransIndex { get; set; }

    public DateTime? TransDate { get; set; }

    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public decimal? Pokey { get; set; }

    public DateTime? Podate { get; set; }

    public int? Sono { get; set; }

    public string? ReferenceNo { get; set; }

    public string? DeliveryNote { get; set; }

    public string? Remarks { get; set; }

    public string? PreparedBy { get; set; }

    public string? ReceivedBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Poqty { get; set; }

    public decimal? Poprice { get; set; }

    public decimal? Poamount { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Prdqty { get; set; }

    public decimal? Retqty { get; set; }

    public decimal? Outqty { get; set; }

    public decimal? Rejqty { get; set; }

    public decimal? Adjqty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? UnitAmount { get; set; }

    public string? BatchNo { get; set; }

    public string? PackSize { get; set; }

    public string? LotNo { get; set; }

    public string? ExpDate { get; set; }

    public short? LocationId { get; set; }

    public string? Location { get; set; }

    public short? NewLocationId { get; set; }

    public string? NewLocation { get; set; }

    public string? ItemRemarks { get; set; }

    public decimal? Recpcs { get; set; }

    public decimal? Prdpcs { get; set; }

    public decimal? Retpcs { get; set; }

    public decimal? Outpcs { get; set; }

    public decimal? Rejpcs { get; set; }

    public decimal? Adjpcs { get; set; }

    public decimal? UnitValue { get; set; }

    public decimal? QtyWt { get; set; }

    public decimal? Storeqty { get; set; }

    public decimal? Storepcs { get; set; }

    public int? Storeid { get; set; }

    public string? Storename { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Wastepcs { get; set; }

    public decimal? Varqty { get; set; }

    public decimal? Varpcs { get; set; }

    public decimal? Totalpcs { get; set; }

    public short? IsPosted { get; set; }

    public decimal? Stationqty { get; set; }

    public decimal? Stationpcs { get; set; }

    public int? CustomerId { get; set; }

    public decimal? InvoiceNo { get; set; }

    public decimal? Bpdrqty { get; set; }

    public decimal? Bpdrpcs { get; set; }

    public decimal? Empqty { get; set; }

    public decimal? Emppcs { get; set; }

    public decimal? Begqty { get; set; }

    public decimal? Begpcs { get; set; }

    public string? Classtype { get; set; }

    public decimal? Transinqty { get; set; }

    public decimal? Transinpcs { get; set; }

    public decimal? Transoutqty { get; set; }

    public decimal? Transoutpcs { get; set; }

    public short? IsApproved { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? Classification { get; set; }

    public virtual CustomerPo? CustomerPo { get; set; }
}
