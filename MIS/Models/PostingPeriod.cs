using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class PostingPeriod
{
    public int Id { get; set; }

    public int? ActiveMonth { get; set; }

    public int? ActiveYear { get; set; }
}
