using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerPomonitoring
{
    public decimal TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? Podate { get; set; }

    public int Pono { get; set; }

    public decimal CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? RequestBy { get; set; }

    public string? DeliverTo { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? Remarks { get; set; }

    public int? Sono { get; set; }

    public string? Jono { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal QtyDel { get; set; }

    public decimal? Balance { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? UnitAmount { get; set; }

    public string? PackSize { get; set; }

    public short? IsClosed { get; set; }

    public string? ValidateBy { get; set; }

    public DateTime? ValidatedDate { get; set; }

    public decimal? DetailsId { get; set; }

    public decimal? Recqty { get; set; }

    public decimal? Recpcs { get; set; }

    public short? IsComplete { get; set; }

    public short? IsConfirm { get; set; }

    public string? ConfirmBy { get; set; }

    public DateTime? ConfirmDate { get; set; }

    public decimal? QtyWt { get; set; }

    public short? IsAdditional { get; set; }
}
