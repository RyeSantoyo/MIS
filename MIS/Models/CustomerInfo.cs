using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class CustomerInfo
{
    public decimal CustId { get; set; }

    public int? Clientid { get; set; }

    public string? CustomerNo { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? TradeName { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public string? DeliveryAddress { get; set; }

    public string? OfficeTelNo { get; set; }

    public string? OfficeFaxNo { get; set; }

    public string? OfficeMobileNo { get; set; }

    public string? CountryCode { get; set; }

    public string? CountryName { get; set; }

    public string? Vatno { get; set; }

    public string? BusinessStyle { get; set; }

    public short? TaxLiable { get; set; }

    public string? GroupName { get; set; }

    public string? CategoryName { get; set; }

    public string? AreaName { get; set; }

    public int? BillToPartyId { get; set; }

    public string? BillToPartyName { get; set; }

    public string? BillToPartyAddress { get; set; }

    public int? SalesId { get; set; }

    public string? SalesPersonel { get; set; }

    public int? CreditTerms { get; set; }

    public decimal? CreditLimit { get; set; }

    public string? CollectionSchedule { get; set; }

    public string? CollectionAddress { get; set; }

    public string? ContactPerson { get; set; }

    public string? Designation { get; set; }

    public string? TelNo { get; set; }

    public string? MobileNo { get; set; }

    public string? Email { get; set; }

    public short? IsActive { get; set; }

    public decimal? Discounts { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public short? IsStoreBranch { get; set; }

    public virtual ICollection<Collection> Collection { get; set; } = new List<Collection>();

    public virtual ICollection<CustomerOrder> CustomerOrder { get; set; } = new List<CustomerOrder>();

    public virtual ICollection<CustomerPo> CustomerPo { get; set; } = new List<CustomerPo>();

    public virtual ICollection<Quotation> Quotation { get; set; } = new List<Quotation>();

    public virtual ICollection<SalesOrder> SalesOrder { get; set; } = new List<SalesOrder>();
}
