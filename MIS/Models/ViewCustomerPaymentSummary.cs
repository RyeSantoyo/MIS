using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewCustomerPaymentSummary
{
    public int? Clientid { get; set; }

    public string? CustomerName { get; set; }

    public decimal? CustId { get; set; }

    public string? Drsitype { get; set; }

    public decimal? Drsino { get; set; }

    public decimal? AmountDue { get; set; }

    public decimal? AmountPaid { get; set; }

    public decimal? Adjustment { get; set; }

    public decimal? Ewt { get; set; }

    public decimal? Balance { get; set; }
}
