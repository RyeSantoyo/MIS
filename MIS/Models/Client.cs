using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Client
{
    public int Clientid { get; set; }

    public string? Clientname { get; set; }

    public string? Clientaddress { get; set; }

    public string? Clienttelno { get; set; }

    public string? Clientfaxno { get; set; }

    public string? Clientemail { get; set; }
}
