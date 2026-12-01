using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewConsolidatedSales
{
    public int Id { get; set; }

    public DateTime? SalesDate { get; set; }

    public int? CustId { get; set; }

    public string? CustomerNo { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public decimal? GrossSales { get; set; }

    public decimal? NetGross { get; set; }

    public decimal? VatSales { get; set; }

    public decimal? VatExSales { get; set; }

    public decimal? ServiceCharge { get; set; }

    public decimal? MandatedDiscounts { get; set; }

    public decimal? VatDeductions { get; set; }

    public decimal? DiplomatVat { get; set; }

    public decimal? Refund { get; set; }

    public decimal? Complementary { get; set; }

    public decimal? PromoDiscounts { get; set; }

    public decimal? Vat { get; set; }

    public decimal? SalesPos { get; set; }

    public decimal? OldTotal { get; set; }

    public decimal? NewTotal { get; set; }

    public decimal? DiffTotal { get; set; }

    public decimal? CashPos { get; set; }

    public decimal? ActualDeposit { get; set; }

    public decimal? CashDiff { get; set; }

    public decimal? Ccpos { get; set; }

    public decimal? Bdoterminal { get; set; }

    public decimal? Mbtcterminal { get; set; }

    public decimal? Ccdiff { get; set; }

    public decimal? Gcash { get; set; }

    public decimal? PayMaya { get; set; }

    public decimal? Bdopay { get; set; }

    public decimal? Gcashcollect { get; set; }

    public decimal? PayMayaCollect { get; set; }

    public decimal? Bdocollect { get; set; }

    public decimal? EpaymentDiff { get; set; }

    public decimal? Mbtcpos { get; set; }

    public decimal? Bdopos { get; set; }

    public decimal? Mbtccollection { get; set; }

    public decimal? Bdocollection { get; set; }

    public decimal? BankDiff { get; set; }

    public decimal? GrabPay { get; set; }

    public decimal? Gcredeem { get; set; }

    public decimal? PayMayaInvoice { get; set; }

    public decimal? NonPossales { get; set; }

    public decimal? GiftCertificate { get; set; }

    public decimal? ThermalBag { get; set; }

    public decimal? TotalActualCollections { get; set; }

    public decimal? CollectionDiff { get; set; }

    public string? Remarks { get; set; }

    public decimal? GuestPos { get; set; }

    public decimal? GueastActual { get; set; }

    public decimal? Average { get; set; }

    public int? NumTrans { get; set; }

    public int? DineIn { get; set; }

    public int? DineOut { get; set; }

    public int? Grab { get; set; }

    public int? BegTrans { get; set; }

    public int? EndingTrans { get; set; }

    public decimal? TotalSales { get; set; }

    public decimal? DineInAmount { get; set; }

    public decimal? DineOutAmount { get; set; }

    public decimal? GrabAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public short? IsPosted { get; set; }

    public DateTime? DatePosted { get; set; }

    public decimal? Spdiscounts { get; set; }

    public decimal? Nadiscounts { get; set; }
}
