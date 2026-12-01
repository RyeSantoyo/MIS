using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerCategory
{
    public int CustomerCategoryId { get; set; }

    public int? Clientid { get; set; }

    public string? CategoryName { get; set; }
}
