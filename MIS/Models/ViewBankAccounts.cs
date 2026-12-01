using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewBankAccounts
{
    public int AccountId { get; set; }

    public int Clientid { get; set; }

    public string AccountNo { get; set; } = null!;

    public int? BankId { get; set; }

    public string? BankName { get; set; }

    public string? BankCode { get; set; }

    public string? BankInfo { get; set; }
}
