using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerPodetails
{
    public decimal DetailsId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? Podate { get; set; }

    public int? Pono { get; set; }

    public decimal? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Qty { get; set; }

    public string? Unit { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? UnitAmount { get; set; }

    public string? PackSize { get; set; }

    public decimal? Usage { get; set; }

    public decimal? DaysLast { get; set; }

    public decimal? Ending { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual CustomerPo? CustomerPo { get; set; }

    public virtual MaterialInfo? MaterialInfo { get; set; }
}
