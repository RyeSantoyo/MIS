using System;
using System.Collections.Generic;

namespace MIS.Models;

public partial class ViewSysAccount
{
    public int UserId { get; set; }

    public string? FullName { get; set; }

    public string? Designation { get; set; }

    public string? Department { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public short? IsSave { get; set; }

    public short? IsDelete { get; set; }

    public short? IsBlock { get; set; }

    public short? IsAdmin { get; set; }

    public short? IsPowerUser { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? EditBy { get; set; }

    public DateTime? EditDate { get; set; }

    public short? IsSupplier { get; set; }

    public short? IsViewSupplier { get; set; }

    public short? IsPurchaseOrder { get; set; }

    public short? IsViewPurchases { get; set; }

    public short? IsPurchasesSummary { get; set; }

    public short? IsPurchaseReport { get; set; }

    public short? IsPurchaesReceive { get; set; }

    public short? IsCustomer { get; set; }

    public short? IsViewCustomer { get; set; }

    public short? IsSales { get; set; }

    public short? IsCustomerGroup { get; set; }

    public short? IsCustomerCategory { get; set; }

    public short? IsClientRequest { get; set; }

    public short? IsBranchOrder { get; set; }

    public short? IsQuotationEntry { get; set; }

    public short? IsDeliveryReceipt { get; set; }

    public short? IsSalesInvoice { get; set; }

    public short? Expr33 { get; set; }

    public short? IsViewRfq { get; set; }

    public short? IsViewBranchOrder { get; set; }

    public short? IsViewQuotation { get; set; }

    public short? IsViewDeliveryReceipt { get; set; }

    public short? IsViewSalesInvoice { get; set; }

    public short? IsCustomerLedger { get; set; }

    public short? IsAranalysis { get; set; }

    public short? IsAr { get; set; }

    public short? IsSoa { get; set; }

    public short? IsDrsummary { get; set; }

    public short? IsSisummary { get; set; }

    public short? IsCollectionSummary { get; set; }

    public short? IsProfit { get; set; }

    public short? IsVatsales { get; set; }

    public short? IsMaterialType { get; set; }

    public short? IsMaterialCategory { get; set; }

    public short? IsMaterialUnit { get; set; }

    public short? IsMaterial { get; set; }

    public short? IsBom { get; set; }

    public short? IsViewMaterial { get; set; }

    public short? IsGoodsReceive { get; set; }

    public short? IsGoodsIssue { get; set; }

    public short? IsProduction { get; set; }

    public short? IsReturn { get; set; }

    public short? IsGoodsTransfer { get; set; }

    public short? IsGoodsAdj { get; set; }

    public short? IsGoodsMovement { get; set; }

    public short? IsDailyProduction { get; set; }

    public short? IsInventoryLedger { get; set; }

    public short? IsRunningInventory { get; set; }

    public string? IsStoreInventory { get; set; }

    public short? IsBank { get; set; }

    public short? IsBankAccounts { get; set; }

    public short? IsGlaccounts { get; set; }

    public short? IsCostCenter { get; set; }

    public short? IsPostPayable { get; set; }

    public short? IsAccountPayable { get; set; }

    public short? IsVoucher { get; set; }

    public short? IsJournal { get; set; }

    public short? IsCheckMonitoring { get; set; }

    public short? IsVoucherSummary { get; set; }

    public short? IsPayeeLedger { get; set; }

    public short? IsVatpurchases { get; set; }

    public short? IsExpenseByGl { get; set; }

    public short? IsExpenseSummary { get; set; }

    public short? IsBankStatement { get; set; }

    public short? IsUserProfiles { get; set; }

    public short? IsAuditLogs { get; set; }

    public short? IsPostingPeriod { get; set; }

    public short? IsStoreUser { get; set; }

    public int? CustId { get; set; }

    public string? CustomerName { get; set; }

    public short? IsStoreHead { get; set; }

    public string? Storetype { get; set; }

    public short? IsKitchenHead { get; set; }

    public short? IsProductionUser { get; set; }

    public short? RequestId { get; set; }

    public string? RequestGroup { get; set; }
}
