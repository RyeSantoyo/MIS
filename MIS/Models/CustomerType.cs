using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerType
{
    public int CustomerTypeId { get; set; }

    public int? Clientid { get; set; }

    public string? CustomerTypeCode { get; set; }

    public string? CustomerTypeName { get; set; }

    public short? IsRequired { get; set; }
}
