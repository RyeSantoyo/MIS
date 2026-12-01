using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class Suppliers
{
    public decimal SupplierId { get; set; }

    public int? Clientid { get; set; }

    public string? SupplierName { get; set; }

    public string? TradeName { get; set; }

    public string? OfficeAddress { get; set; }

    public string? City { get; set; }

    public string? PlantAddress { get; set; }

    public string? PostalCode { get; set; }

    public string? OfficeTelNo { get; set; }

    public string? OfficeFaxNo { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailAddress { get; set; }

    public decimal? CreditTerms { get; set; }

    public decimal? CreditLimit { get; set; }

    public string? SupplierTin { get; set; }

    public short? TaxLiable { get; set; }

    public string? Atcid { get; set; }

    public string? CountryCode { get; set; }

    public string? CountryName { get; set; }

    public string? ContactPerson { get; set; }

    public string? Designation { get; set; }

    public string? DeliverySchedule { get; set; }

    public string? AccountName { get; set; }

    public string? AccountNo { get; set; }

    public string? BankName { get; set; }

    public string? BankAddress { get; set; }

    public string? PaymentSchedule { get; set; }

    public string? PaymentType { get; set; }

    public short? IsActive { get; set; }

    public short? IsExempt { get; set; }

    public short? SupplierType { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public virtual ICollection<ExpenseHead> ExpenseHead { get; set; } = new List<ExpenseHead>();

    public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<Voucher> Voucher { get; set; } = new List<Voucher>();
}
