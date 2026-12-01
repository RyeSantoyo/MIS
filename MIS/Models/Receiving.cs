using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Receiving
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

    public string? Pokey { get; set; }

    public DateTime? Podate { get; set; }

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

    public DateTime? ExpDate { get; set; }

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

    public decimal? Totalwt { get; set; }

    public short? IsPosted { get; set; }

    public string? DeliveryPersonel { get; set; }

    public string? ClassType { get; set; }

    public short? IsMm { get; set; }

    public DateTime? Mmdate { get; set; }

    public DateTime? DateDelivered { get; set; }

    public DateTime? DateReturned { get; set; }

    public decimal? OriginalQty { get; set; }

    public string? Stockman { get; set; }

    public DateTime? DateReceived { get; set; }

    public string? TransferTo { get; set; }

    public DateTime? DateTransfered { get; set; }

    public string? UponReceiving { get; set; }

    public string? DuringStoring { get; set; }

    public string? ServedToGuest { get; set; }

    public string? Observation { get; set; }

    public string? Step1 { get; set; }

    public string? Step2 { get; set; }

    public string? Step3 { get; set; }

    public string? Findings { get; set; }

    public string? Conclusion { get; set; }

    public string? Recommendation { get; set; }

    public decimal? TotalCost { get; set; }

    public string? FinalAction { get; set; }

    public string? AccomplishedBy { get; set; }

    public DateTime? DateAccomplished { get; set; }

    public short? IsPick { get; set; }
}
