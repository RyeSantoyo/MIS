using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CollectionDetails
{
    public decimal DetailsId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? DocType { get; set; }

    public string? Reference { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public DateTime? Drsidate { get; set; }

    public string? Drsitype { get; set; }

    public decimal? Drsino { get; set; }

    public decimal? AmountDue { get; set; }

    public decimal? AmountPaid { get; set; }

    public decimal? Adjustment { get; set; }

    public decimal? Ewt { get; set; }

    public decimal? Balance { get; set; }

    public string? BankName { get; set; }

    public string? BankBranch { get; set; }

    public string? CheckDate { get; set; }

    public string? CheckNo { get; set; }

    public string? LineRemarks { get; set; }

    public virtual Collection? Collection { get; set; }
}
