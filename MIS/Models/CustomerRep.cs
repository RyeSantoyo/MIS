using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerRep
{
    public int Id { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public string? RequestBy { get; set; }
}
