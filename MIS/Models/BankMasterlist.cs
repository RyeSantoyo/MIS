using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class BankMasterlist
{
    public int BankId { get; set; }

    public int? Clientid { get; set; }

    public string? BankCode { get; set; }

    public string? BankName { get; set; }

    public string? BankBranch { get; set; }

    public short? IsCompany { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }
}
