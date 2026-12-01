using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewProductReturn
{
    public int TransId { get; set; }

    public int? Clientid { get; set; }

    public int? TransYear { get; set; }

    public int? TransNo { get; set; }

    public string? TransType { get; set; }

    public DateTime? TransDate { get; set; }

    public int? LocationId { get; set; }

    public string? CustomerCode { get; set; }

    public string? Location { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public DateTime? DateDelivered { get; set; }

    public string? BatchNo { get; set; }

    public string? ExpDate { get; set; }

    public decimal? OriginalQty { get; set; }

    public decimal? RetQty { get; set; }

    public decimal? RetPcs { get; set; }

    public decimal? QtyWt { get; set; }

    public string? PackSize { get; set; }

    public string? ItemRemarks { get; set; }

    public string? ReferenceNo { get; set; }

    public string? PreparedBy { get; set; }

    public DateTime? DateReturned { get; set; }

    public string? Stockman { get; set; }

    public DateTime? DateReceived { get; set; }

    public string? TransferTo { get; set; }

    public DateTime? DateTransfered { get; set; }

    public string? UponReceiving { get; set; }

    public string? DuringStoring { get; set; }

    public string? ServedToGuest { get; set; }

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

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public short? IsValidated { get; set; }

    public string? ValidatedBy { get; set; }

    public DateTime? ValidatedDate { get; set; }
}
