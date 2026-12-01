using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class SalesOrderDetails
{
    public int TransId { get; set; }

    public int? Clientid { get; set; }

    public DateTime? Sodate { get; set; }

    public decimal? Sono { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public int? ShipToId { get; set; }

    public string? ShipToName { get; set; }

    public string? ShipToAddress { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public string? UoM { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? TotalCost { get; set; }

    public string? PackSize { get; set; }

    public virtual SalesOrder? SalesOrder { get; set; }
}
