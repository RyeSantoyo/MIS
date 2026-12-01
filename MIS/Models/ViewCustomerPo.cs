using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerPo
{
    public decimal TransId { get; set; }

    public int Clientid { get; set; }

    public DateTime? Podate { get; set; }

    public int Pono { get; set; }

    public decimal CustId { get; set; }

    public string? CustomerNo { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public string? RequestBy { get; set; }

    public string? DeliverTo { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? Remarks { get; set; }

    public int? Sono { get; set; }

    public string? Jono { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? EditDate { get; set; }

    public string? EditBy { get; set; }

    public short? IsClosed { get; set; }

    public string? BusinessStyle { get; set; }

    public string? Vatno { get; set; }

    public int? CreditTerms { get; set; }

    public string? ValidateBy { get; set; }

    public DateTime? ValidatedDate { get; set; }

    public short? IsComplete { get; set; }

    public string? City { get; set; }

    public short? IsConfirm { get; set; }

    public string? ConfirmBy { get; set; }

    public DateTime? ConfirmDate { get; set; }

    public short? IsAdditional { get; set; }
}
