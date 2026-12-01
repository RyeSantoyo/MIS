using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerIo
{
    public int Id { get; set; }

    public int? ClientId { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? Code { get; set; }

    public string? PlateNo { get; set; }
}
