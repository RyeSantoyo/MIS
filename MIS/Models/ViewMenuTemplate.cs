using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewMenuTemplate
{
    public int Id { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialName { get; set; }

    public decimal? Srp { get; set; }

    public string? StoreType { get; set; }
}
