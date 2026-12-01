using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class BankAccounts
{
    public int AccountId { get; set; }

    public int Clientid { get; set; }

    public string AccountNo { get; set; } = null!;

    public int? BankId { get; set; }

    public string? BankName { get; set; }

    public string? BankBranch { get; set; }

    public short? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
