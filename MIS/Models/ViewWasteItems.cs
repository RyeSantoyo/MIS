using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewWasteItems
{
    public int Transid { get; set; }

    public int? Clientid { get; set; }

    public int? TransYear { get; set; }

    public decimal? TransNo { get; set; }

    public string? TransType { get; set; }

    public DateTime? TransDate { get; set; }

    public string? ReferenceNo { get; set; }

    public string? Remarks { get; set; }

    public string? PreparedBy { get; set; }

    public string? ReceivedBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? Expr1 { get; set; }

    public decimal? Wasteqty { get; set; }

    public decimal? Wastepcs { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? Unitamount { get; set; }

    public string? ItemRemarks { get; set; }

    public short? LocationId { get; set; }

    public string? Location { get; set; }

    public string? MaterialType { get; set; }

    public int? MaterialGroupId { get; set; }

    public string? MaterialGroupName { get; set; }
}
