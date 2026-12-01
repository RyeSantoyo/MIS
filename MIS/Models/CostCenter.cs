using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CostCenter
{
    public int Id { get; set; }

    public string CostCenterDesc { get; set; } = null!;

    public virtual ICollection<ExpenseHead> ExpenseHead { get; set; } = new List<ExpenseHead>();
}
