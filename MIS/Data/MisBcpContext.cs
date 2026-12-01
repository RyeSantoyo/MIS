using System;
using System.Collections.Generic;
using MIS.Models;
using Microsoft.EntityFrameworkCore;

namespace MIS.Data;

public partial class MisBcpContext : DbContext
{
    public MisBcpContext(DbContextOptions<MisBcpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accounts> Accounts { get; set; }

    public virtual DbSet<BankAccounts> BankAccounts { get; set; }

    public virtual DbSet<BankMasterlist> BankMasterlist { get; set; }

    public virtual DbSet<Bom> Bom { get; set; }

    public virtual DbSet<Bombatch> Bombatch { get; set; }

    public virtual DbSet<Bomsummary> Bomsummary { get; set; }

    public virtual DbSet<BranchRequest> BranchRequest { get; set; }

    public virtual DbSet<BranchRequestDetails> BranchRequestDetails { get; set; }

    public virtual DbSet<Category> Category { get; set; }

    public virtual DbSet<Client> Client { get; set; }

    public virtual DbSet<Collection> Collection { get; set; }

    public virtual DbSet<CollectionDetails> CollectionDetails { get; set; }

    public virtual DbSet<Company> Company { get; set; }

    public virtual DbSet<CostCenter> CostCenter { get; set; }

    public virtual DbSet<Country> Country { get; set; }

    public virtual DbSet<CreditTerms> CreditTerms { get; set; }

    public virtual DbSet<CustomerArea> CustomerArea { get; set; }

    public virtual DbSet<CustomerCategory> CustomerCategory { get; set; }

    public virtual DbSet<CustomerGroup> CustomerGroup { get; set; }

    public virtual DbSet<CustomerInfo> CustomerInfo { get; set; }

    public virtual DbSet<CustomerIo> CustomerIo { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrder { get; set; }

    public virtual DbSet<CustomerOrderDetails> CustomerOrderDetails { get; set; }

    public virtual DbSet<CustomerPo> CustomerPo { get; set; }

    public virtual DbSet<CustomerPodetails> CustomerPodetails { get; set; }

    public virtual DbSet<CustomerPricing> CustomerPricing { get; set; }

    public virtual DbSet<CustomerRep> CustomerRep { get; set; }

    public virtual DbSet<CustomerType> CustomerType { get; set; }

    public virtual DbSet<DeliveryAddress> DeliveryAddress { get; set; }

    public virtual DbSet<DeliveryDetails> DeliveryDetails { get; set; }

    public virtual DbSet<Department> Department { get; set; }

    public virtual DbSet<Ewt> Ewt { get; set; }

    public virtual DbSet<ExpenseAccount> ExpenseAccount { get; set; }

    public virtual DbSet<ExpenseDetails> ExpenseDetails { get; set; }

    public virtual DbSet<ExpenseHead> ExpenseHead { get; set; }

    public virtual DbSet<Glaccounts> Glaccounts { get; set; }

    public virtual DbSet<Glgroup> Glgroup { get; set; }

    public virtual DbSet<Jvdetails> Jvdetails { get; set; }

    public virtual DbSet<Jvheaders> Jvheaders { get; set; }

    public virtual DbSet<MaterialGroup> MaterialGroup { get; set; }

    public virtual DbSet<MaterialInfo> MaterialInfo { get; set; }

    public virtual DbSet<MaterialMeasurement> MaterialMeasurement { get; set; }

    public virtual DbSet<MaterialType> MaterialType { get; set; }

    public virtual DbSet<MenuTemplate> MenuTemplate { get; set; }

    public virtual DbSet<Parameters> Parameters { get; set; }

    public virtual DbSet<PostInvoice> PostInvoice { get; set; }

    public virtual DbSet<PostingPeriod> PostingPeriod { get; set; }

    public virtual DbSet<ProductReturn> ProductReturn { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrder { get; set; }

    public virtual DbSet<PurchaseOrderDetails> PurchaseOrderDetails { get; set; }

    public virtual DbSet<Quotation> Quotation { get; set; }

    public virtual DbSet<QuotationDetails> QuotationDetails { get; set; }

    public virtual DbSet<Receiving> Receiving { get; set; }

    public virtual DbSet<RequestOrder> RequestOrder { get; set; }

    public virtual DbSet<RequestOrderDetails> RequestOrderDetails { get; set; }

    public virtual DbSet<Rfq> Rfq { get; set; }

    public virtual DbSet<SalesConso> SalesConso { get; set; }

    public virtual DbSet<SalesOrder> SalesOrder { get; set; }

    public virtual DbSet<SalesOrderDetails> SalesOrderDetails { get; set; }

    public virtual DbSet<SalesPersonel> SalesPersonel { get; set; }

    public virtual DbSet<SalesTransaction> SalesTransaction { get; set; }

    public virtual DbSet<SalesTransactionDetails> SalesTransactionDetails { get; set; }

    public virtual DbSet<StationClass> StationClass { get; set; }

    public virtual DbSet<StationDetails> StationDetails { get; set; }

    public virtual DbSet<StorageLocation> StorageLocation { get; set; }

    public virtual DbSet<StoreDetails> StoreDetails { get; set; }

    public virtual DbSet<StoreInventory> StoreInventory { get; set; }

    public virtual DbSet<Suppliers> Suppliers { get; set; }

    public virtual DbSet<Sysaccount> Sysaccount { get; set; }

    public virtual DbSet<Syslogs> Syslogs { get; set; }

    public virtual DbSet<SystemVersion> SystemVersion { get; set; }

    public virtual DbSet<TempAging> TempAging { get; set; }

    public virtual DbSet<TempBankStatement> TempBankStatement { get; set; }

    public virtual DbSet<TempDeliveryDetails> TempDeliveryDetails { get; set; }

    public virtual DbSet<TempInventory> TempInventory { get; set; }

    public virtual DbSet<TempOrderSummary> TempOrderSummary { get; set; }

    public virtual DbSet<UoM> UoM { get; set; }

    public virtual DbSet<ViewBankAccounts> ViewBankAccounts { get; set; }

    public virtual DbSet<ViewBankStatement> ViewBankStatement { get; set; }

    public virtual DbSet<ViewBankStatementSummary> ViewBankStatementSummary { get; set; }

    public virtual DbSet<ViewBomprinting> ViewBomprinting { get; set; }

    public virtual DbSet<ViewBomsummary> ViewBomsummary { get; set; }

    public virtual DbSet<ViewCollection> ViewCollection { get; set; }

    public virtual DbSet<ViewCollectionDetails> ViewCollectionDetails { get; set; }

    public virtual DbSet<ViewConsolidatedSales> ViewConsolidatedSales { get; set; }

    public virtual DbSet<ViewCustomerAging> ViewCustomerAging { get; set; }

    public virtual DbSet<ViewCustomerDeliverySummary> ViewCustomerDeliverySummary { get; set; }

    public virtual DbSet<ViewCustomerInfo> ViewCustomerInfo { get; set; }

    public virtual DbSet<ViewCustomerOrder> ViewCustomerOrder { get; set; }

    public virtual DbSet<ViewCustomerOrderDetails> ViewCustomerOrderDetails { get; set; }

    public virtual DbSet<ViewCustomerOrderDetails2> ViewCustomerOrderDetails2 { get; set; }

    public virtual DbSet<ViewCustomerPaymentLedger> ViewCustomerPaymentLedger { get; set; }

    public virtual DbSet<ViewCustomerPaymentSummary> ViewCustomerPaymentSummary { get; set; }

    public virtual DbSet<ViewCustomerPo> ViewCustomerPo { get; set; }

    public virtual DbSet<ViewCustomerPodetails> ViewCustomerPodetails { get; set; }

    public virtual DbSet<ViewCustomerPomonitoring> ViewCustomerPomonitoring { get; set; }

    public virtual DbSet<ViewDeliveryOrder> ViewDeliveryOrder { get; set; }

    public virtual DbSet<ViewDetailsSummary> ViewDetailsSummary { get; set; }

    public virtual DbSet<ViewExpense> ViewExpense { get; set; }

    public virtual DbSet<ViewExpenseDetails> ViewExpenseDetails { get; set; }

    public virtual DbSet<ViewMaterialInfo> ViewMaterialInfo { get; set; }

    public virtual DbSet<ViewMenuTemplate> ViewMenuTemplate { get; set; }

    public virtual DbSet<ViewMonthlySales> ViewMonthlySales { get; set; }

    public virtual DbSet<ViewPaymentSummary> ViewPaymentSummary { get; set; }

    public virtual DbSet<ViewPoitemsDelivered> ViewPoitemsDelivered { get; set; }

    public virtual DbSet<ViewPoreceivingSummary> ViewPoreceivingSummary { get; set; }

    public virtual DbSet<ViewPostInvoice> ViewPostInvoice { get; set; }

    public virtual DbSet<ViewPostInvoiceSummary> ViewPostInvoiceSummary { get; set; }

    public virtual DbSet<ViewPostPayments> ViewPostPayments { get; set; }

    public virtual DbSet<ViewProductReturn> ViewProductReturn { get; set; }

    public virtual DbSet<ViewProductionItem> ViewProductionItem { get; set; }

    public virtual DbSet<ViewPurchaseDelivery> ViewPurchaseDelivery { get; set; }

    public virtual DbSet<ViewPurchaseMonitoring> ViewPurchaseMonitoring { get; set; }

    public virtual DbSet<ViewPurchaseOrder> ViewPurchaseOrder { get; set; }

    public virtual DbSet<ViewPurchaseOrderDetails> ViewPurchaseOrderDetails { get; set; }

    public virtual DbSet<ViewQuotation> ViewQuotation { get; set; }

    public virtual DbSet<ViewReceiving> ViewReceiving { get; set; }

    public virtual DbSet<ViewReceivingInventory> ViewReceivingInventory { get; set; }

    public virtual DbSet<ViewReceivingSummary> ViewReceivingSummary { get; set; }

    public virtual DbSet<ViewReceivingSummaryByBatch> ViewReceivingSummaryByBatch { get; set; }

    public virtual DbSet<ViewReceivingSummaryByLocation> ViewReceivingSummaryByLocation { get; set; }

    public virtual DbSet<ViewReceivingSummaryByLocationBatch> ViewReceivingSummaryByLocationBatch { get; set; }

    public virtual DbSet<ViewRequestOrderDetails> ViewRequestOrderDetails { get; set; }

    public virtual DbSet<ViewRunningInventory> ViewRunningInventory { get; set; }

    public virtual DbSet<ViewRunningInventoryByBatch> ViewRunningInventoryByBatch { get; set; }

    public virtual DbSet<ViewRunningInventoryByLocation> ViewRunningInventoryByLocation { get; set; }

    public virtual DbSet<ViewRunningInventoryByLocationBatch> ViewRunningInventoryByLocationBatch { get; set; }

    public virtual DbSet<ViewSalesOrder> ViewSalesOrder { get; set; }

    public virtual DbSet<ViewSalesTransactions> ViewSalesTransactions { get; set; }

    public virtual DbSet<ViewSoldItemsSummary> ViewSoldItemsSummary { get; set; }

    public virtual DbSet<ViewSoldItemsSummaryByBatch> ViewSoldItemsSummaryByBatch { get; set; }

    public virtual DbSet<ViewSoldItemsSummaryByLocation> ViewSoldItemsSummaryByLocation { get; set; }

    public virtual DbSet<ViewStation> ViewStation { get; set; }

    public virtual DbSet<ViewStationDetails> ViewStationDetails { get; set; }

    public virtual DbSet<ViewStationInventory> ViewStationInventory { get; set; }

    public virtual DbSet<ViewStoreDeliverySummary> ViewStoreDeliverySummary { get; set; }

    public virtual DbSet<ViewStoreDetails> ViewStoreDetails { get; set; }

    public virtual DbSet<ViewStoreInventory> ViewStoreInventory { get; set; }

    public virtual DbSet<ViewStoreRunningInventory> ViewStoreRunningInventory { get; set; }

    public virtual DbSet<ViewStoreSummary> ViewStoreSummary { get; set; }

    public virtual DbSet<ViewStoreSummaryByPd> ViewStoreSummaryByPd { get; set; }

    public virtual DbSet<ViewSysAccount> ViewSysAccount { get; set; }

    public virtual DbSet<ViewTempExpenseByGl> ViewTempExpenseByGl { get; set; }

    public virtual DbSet<ViewTempInventory> ViewTempInventory { get; set; }

    public virtual DbSet<ViewTempOrderSummary> ViewTempOrderSummary { get; set; }

    public virtual DbSet<ViewVoucher> ViewVoucher { get; set; }

    public virtual DbSet<ViewVoucherDetails> ViewVoucherDetails { get; set; }

    public virtual DbSet<ViewVoucherPaymentSummary> ViewVoucherPaymentSummary { get; set; }

    public virtual DbSet<ViewVoucherPayments> ViewVoucherPayments { get; set; }

    public virtual DbSet<ViewWasteItems> ViewWasteItems { get; set; }

    public virtual DbSet<ViewYtdsales> ViewYtdsales { get; set; }

    public virtual DbSet<Voucher> Voucher { get; set; }

    public virtual DbSet<VoucherDetails> VoucherDetails { get; set; }

    public virtual DbSet<VoucherPayments> VoucherPayments { get; set; }

    public virtual DbSet<WasteItem> WasteItem { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Accounts>(entity =>
        {
            entity.HasKey(e => e.Account);

            entity.Property(e => e.Account)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Remarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BankAccounts>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.AccountNo });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.AccountId)
                .ValueGeneratedOnAdd()
                .HasColumnName("AccountID");
            entity.Property(e => e.BankBranch).HasMaxLength(100);
            entity.Property(e => e.BankId).HasColumnName("BankID");
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<BankMasterlist>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BankBranch).HasMaxLength(100);
            entity.Property(e => e.BankCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BankId)
                .ValueGeneratedOnAdd()
                .HasColumnName("BankID");
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Bom>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BOM");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EffectiveDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialCode2).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialName2).HasMaxLength(100);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.StandardQty).HasColumnType("money");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UoM)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Bombatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BOMBatch");

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Fcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FCode");
            entity.Property(e => e.Fname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FName");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.ProductionDate).HasColumnType("datetime");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("money");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.WasteQty).HasColumnType("money");
        });

        modelBuilder.Entity<Bomsummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BOMSummary");

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<BranchRequest>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.Rono });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Rono).HasColumnName("RONo");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Jono)
                .HasMaxLength(50)
                .HasColumnName("JONo");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Rodate)
                .HasColumnType("datetime")
                .HasColumnName("RODate");
            entity.Property(e => e.Sono)
                .HasMaxLength(50)
                .HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.ValidateBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<BranchRequestDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Rodate)
                .HasColumnType("datetime")
                .HasColumnName("RODate");
            entity.Property(e => e.Rono).HasColumnName("RONo");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.Cust).WithMany()
                .HasForeignKey(d => d.CustId)
                .HasConstraintName("FK_BranchRequestDetails_CustomerInfo");

            entity.HasOne(d => d.BranchRequest).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Rono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_BranchRequestDetails_BranchRequest");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CatId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CatID");
            entity.Property(e => e.Category1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Category");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("CLIENT");

            entity.Property(e => e.Clientid)
                .ValueGeneratedNever()
                .HasColumnName("CLIENTID");
            entity.Property(e => e.Clientaddress)
                .HasMaxLength(100)
                .HasColumnName("CLIENTADDRESS");
            entity.Property(e => e.Clientemail)
                .HasMaxLength(50)
                .HasColumnName("CLIENTEMAIL");
            entity.Property(e => e.Clientfaxno)
                .HasMaxLength(50)
                .HasColumnName("CLIENTFAXNO");
            entity.Property(e => e.Clientname)
                .HasMaxLength(100)
                .HasColumnName("CLIENTNAME");
            entity.Property(e => e.Clienttelno)
                .HasMaxLength(50)
                .HasColumnName("CLIENTTELNO");
        });

        modelBuilder.Entity<Collection>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.DocType, e.Reference });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.BankBranch).HasMaxLength(50);
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.CheckAmount).HasColumnType("money");
            entity.Property(e => e.CheckDate).HasMaxLength(50);
            entity.Property(e => e.CheckNo).HasMaxLength(50);
            entity.Property(e => e.CollectedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CollectedDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentType).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.TotalAdjustment).HasColumnType("money");
            entity.Property(e => e.TotalBalance).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalTax).HasColumnType("money");
            entity.Property(e => e.Totalamountpaid)
                .HasColumnType("money")
                .HasColumnName("totalamountpaid");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");

            entity.HasOne(d => d.Cust).WithMany(p => p.Collection)
                .HasForeignKey(d => d.CustId)
                .HasConstraintName("FK_Collection_CustomerInfo");
        });

        modelBuilder.Entity<CollectionDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.AmountDue).HasColumnType("money");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BankBranch)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.BankName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CheckDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CheckNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Drsidate)
                .HasColumnType("datetime")
                .HasColumnName("DRSIDate");
            entity.Property(e => e.Drsino)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DRSINo");
            entity.Property(e => e.Drsitype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DRSIType");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.LineRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.Reference).HasMaxLength(50);

            entity.HasOne(d => d.Collection).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.DocType, d.Reference })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CollectionDetails_Collection");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CompanyCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(120)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<CostCenter>(entity =>
        {
            entity.HasKey(e => e.CostCenterDesc);

            entity.Property(e => e.CostCenterDesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CountryCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CountryId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CountryID");
            entity.Property(e => e.CountryName).HasMaxLength(100);
        });

        modelBuilder.Entity<CreditTerms>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.TermDesc).HasMaxLength(50);
            entity.Property(e => e.TermId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TermID");
        });

        modelBuilder.Entity<CustomerArea>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AreaName).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerAreaId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CustomerAreaID");
        });

        modelBuilder.Entity<CustomerCategory>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CategoryName).HasMaxLength(50);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerCategoryId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CustomerCategoryID");
        });

        modelBuilder.Entity<CustomerGroup>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerGroupId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CustomerGroupID");
            entity.Property(e => e.GroupName).HasMaxLength(50);
        });

        modelBuilder.Entity<CustomerInfo>(entity =>
        {
            entity.HasKey(e => e.CustId);

            entity.Property(e => e.CustId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.AreaName).HasMaxLength(50);
            entity.Property(e => e.BillToPartyAddress).HasMaxLength(200);
            entity.Property(e => e.BillToPartyId).HasColumnName("BillToPartyID");
            entity.Property(e => e.BillToPartyName).HasMaxLength(200);
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CategoryName).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CollectionAddress).HasMaxLength(100);
            entity.Property(e => e.CollectionSchedule).HasMaxLength(50);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CountryCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CountryName).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreditLimit).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.CustomerNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.Discounts).HasColumnType("money");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue((short)0);
            entity.Property(e => e.IsStoreBranch).HasDefaultValue((short)0);
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.OfficeFaxNo).HasMaxLength(50);
            entity.Property(e => e.OfficeMobileNo).HasMaxLength(50);
            entity.Property(e => e.OfficeTelNo).HasMaxLength(50);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.TelNo).HasMaxLength(50);
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.Vatno)
                .HasMaxLength(50)
                .HasColumnName("VATNo");
        });

        modelBuilder.Entity<CustomerIo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CustomerIO");

            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.PlateNo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.InvoiceType, e.InvoiceNo }).HasName("PK_Transactions");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DateCountered).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.DispatchedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DriverName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.PaymentRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PlateNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QuoteNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SalesId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONO");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalWt).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.VatAmount).HasColumnType("money");
            entity.Property(e => e.Vattype).HasColumnName("VATType");

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerOrder)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_CustomerOrder_CustomerInfo1");
        });

        modelBuilder.Entity<CustomerOrderDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LineRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId)
                .HasDefaultValue(1)
                .HasColumnName("LocationID");
            entity.Property(e => e.LocationName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.RetPcs)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.RetQty)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.RetUnit)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.MaterialInfo).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.MaterialCode })
                .HasConstraintName("FK_CustomerOrderDetails_MaterialInfo");

            entity.HasOne(d => d.CustomerOrder).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.InvoiceType, d.InvoiceNo })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CustomerOrderDetails_CustomerOrder");
        });

        modelBuilder.Entity<CustomerPo>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.Pono }).HasName("PK_CustomerPO_1");

            entity.ToTable("CustomerPO");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.ConfirmBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.IsAdditional).HasDefaultValue((short)0);
            entity.Property(e => e.IsClosed).HasDefaultValue((short)0);
            entity.Property(e => e.IsComplete).HasDefaultValue((short)0);
            entity.Property(e => e.IsConfirm).HasDefaultValue((short)0);
            entity.Property(e => e.Jono)
                .HasMaxLength(50)
                .HasColumnName("JONo");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.ValidateBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Cust).WithMany(p => p.CustomerPo)
                .HasForeignKey(d => d.CustId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerPO_CustomerInfo1");
        });

        modelBuilder.Entity<CustomerPodetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CustomerPODetails");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DaysLast).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Ending).HasColumnType("money");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.Usage).HasColumnType("money");

            entity.HasOne(d => d.MaterialInfo).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.MaterialCode })
                .HasConstraintName("FK_CustomerPODetails_MaterialInfo");

            entity.HasOne(d => d.CustomerPo).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Pono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CustomerPODetails_CustomerPO");
        });

        modelBuilder.Entity<CustomerPricing>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerAddress).HasMaxLength(200);
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialSpecs).HasMaxLength(100);
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SellingPrice).HasColumnType("money");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.Validity).HasColumnType("datetime");
        });

        modelBuilder.Entity<CustomerRep>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.RequestBy)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CustomerType>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerTypeCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerTypeId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CustomerTypeID");
            entity.Property(e => e.CustomerTypeName).HasMaxLength(100);
            entity.Property(e => e.IsRequired).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<DeliveryAddress>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Custid).HasColumnName("CUSTID");
            entity.Property(e => e.DelId)
                .ValueGeneratedOnAdd()
                .HasColumnName("DelID");
            entity.Property(e => e.DeliveryAddress1)
                .HasMaxLength(100)
                .HasColumnName("DeliveryAddress");
        });

        modelBuilder.Entity<DeliveryDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Unit2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UnitValue).HasColumnType("money");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.CustomerPo).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Sono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_DeliveryDetails_CustomerPO");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Department1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Department");
            entity.Property(e => e.Id).HasColumnName("ID");
        });

        modelBuilder.Entity<Ewt>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EWT");

            entity.Property(e => e.Ewtcode)
                .HasMaxLength(255)
                .HasColumnName("EWTCode");
            entity.Property(e => e.Ewtdesc)
                .HasMaxLength(255)
                .HasColumnName("EWTDesc");
            entity.Property(e => e.IsActive).HasDefaultValue((short)0);
            entity.Property(e => e.Perc).HasColumnType("money");
        });

        modelBuilder.Entity<ExpenseAccount>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Account).HasMaxLength(120);
            entity.Property(e => e.AccountGroup).HasMaxLength(120);
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Ewt)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("EWT");
            entity.Property(e => e.ExpenseId).HasColumnName("ExpenseID");
            entity.Property(e => e.ExpenseNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Gross).HasColumnType("money");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Persent)
                .HasColumnType("money")
                .HasColumnName("persent");
        });

        modelBuilder.Entity<ExpenseDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Account).HasMaxLength(100);
            entity.Property(e => e.ActualDateFrom).HasColumnType("datetime");
            entity.Property(e => e.ActualDateTo).HasColumnType("datetime");
            entity.Property(e => e.Amount).HasColumnType("money");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Drno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("DRNo");
            entity.Property(e => e.ExpenseDate).HasColumnType("datetime");
            entity.Property(e => e.ExpenseId).HasColumnName("ExpenseID");
            entity.Property(e => e.ExpenseNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ExpenseType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.InvoiceNo).HasMaxLength(30);
            entity.Property(e => e.IsVat)
                .HasDefaultValue((short)0)
                .HasColumnName("IsVAT");
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.Orprdate)
                .HasColumnType("datetime")
                .HasColumnName("ORPRDate");
            entity.Property(e => e.Orprno)
                .HasMaxLength(50)
                .HasColumnName("ORPRNo");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PONo");
            entity.Property(e => e.Remarks).HasMaxLength(250);
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.ExpenseNoNavigation).WithMany()
                .HasForeignKey(d => d.ExpenseNo)
                .HasConstraintName("FK_ExpenseDetails_ExpenseHead");
        });

        modelBuilder.Entity<ExpenseHead>(entity =>
        {
            entity.HasKey(e => e.ExpenseNo);

            entity.Property(e => e.ExpenseNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AuditedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BankAccountId).HasColumnName("BankAccountID");
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.CheckedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ChequeDate).HasColumnType("datetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CostCenter)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Drno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("DRNo");
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ExpenseDate).HasColumnType("datetime");
            entity.Property(e => e.ExpenseId)
                .ValueGeneratedOnAdd()
                .HasColumnName("ExpenseID");
            entity.Property(e => e.ExpenseMonth)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ExpenseType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IsWithOr)
                .HasDefaultValue((short)1)
                .HasColumnName("IsWithOR");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PayeeName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PostedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RecordedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCredit).HasColumnType("money");
            entity.Property(e => e.TotalDebit).HasColumnType("money");
            entity.Property(e => e.UserId)
                .HasMaxLength(25)
                .HasColumnName("UserID");

            entity.HasOne(d => d.CostCenterNavigation).WithMany(p => p.ExpenseHead)
                .HasForeignKey(d => d.CostCenter)
                .HasConstraintName("FK_ExpenseHead_CostCenter");

            entity.HasOne(d => d.Supplier).WithMany(p => p.ExpenseHead)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK_ExpenseHead_Suppliers");
        });

        modelBuilder.Entity<Glaccounts>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.Glno });

            entity.ToTable("GLAccounts");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Glno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GLNo");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(100)
                .HasColumnName("GLAccount");
            entity.Property(e => e.GlgroupDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GLGroupDesc");
            entity.Property(e => e.GlgroupNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GLGroupNo");
            entity.Property(e => e.Glid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("GLID");
            entity.Property(e => e.Gltype)
                .HasMaxLength(50)
                .HasColumnName("GLType");
        });

        modelBuilder.Entity<Glgroup>(entity =>
        {
            entity.HasKey(e => e.GlgroupNo);

            entity.ToTable("GLGroup");

            entity.Property(e => e.GlgroupNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GLGroupNo");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.GlgroupDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GLGroupDesc");
            entity.Property(e => e.Glid)
                .ValueGeneratedOnAdd()
                .HasColumnName("GLID");
        });

        modelBuilder.Entity<Jvdetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("JVDetails");

            entity.Property(e => e.Code)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Jvno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("JVNo");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Jvheaders>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("JVHeaders");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Jvdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("JVDate");
            entity.Property(e => e.Jvno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("JVNo");
            entity.Property(e => e.Particulars)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RefNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.TotCredit).HasColumnType("money");
            entity.Property(e => e.TotDebit).HasColumnType("money");
        });

        modelBuilder.Entity<MaterialGroup>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialGroupCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialGroupId)
                .ValueGeneratedOnAdd()
                .HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
        });

        modelBuilder.Entity<MaterialInfo>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.MaterialCode });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CostPrice).HasColumnType("money");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.IsBlock).HasDefaultValue((short)0);
            entity.Property(e => e.IsDinning).HasDefaultValue((short)0);
            entity.Property(e => e.IsExpired).HasDefaultValue((short)0);
            entity.Property(e => e.IsPurchaseItem).HasDefaultValue((short)0);
            entity.Property(e => e.IsWt).HasDefaultValue((short)0);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialId).ValueGeneratedOnAdd();
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialSpecs).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinOrder).HasMaxLength(50);
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Origin).HasMaxLength(50);
            entity.Property(e => e.PackType).HasMaxLength(50);
            entity.Property(e => e.PurchasePrice).HasColumnType("money");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SellingPrice).HasColumnType("money");
            entity.Property(e => e.ShelfLife).HasMaxLength(50);
            entity.Property(e => e.SpassNo).HasMaxLength(50);
            entity.Property(e => e.StandardPrice).HasColumnType("money");
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StoreType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MaterialMeasurement>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Qty1).HasColumnType("money");
            entity.Property(e => e.Qty2).HasColumnType("money");
            entity.Property(e => e.Uom1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("UOM1");
            entity.Property(e => e.Uom2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("UOM2");
        });

        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Createdby).HasMaxLength(100);
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialTypeCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialTypeId)
                .ValueGeneratedOnAdd()
                .HasColumnName("MaterialTypeID");
            entity.Property(e => e.MaterialTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<MenuTemplate>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Srp)
                .HasColumnType("money")
                .HasColumnName("SRP");
            entity.Property(e => e.StoreType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Parameters>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AuditedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CheckedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.PostedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RecordedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.VerifiedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PostInvoice>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.BankName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CheckNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CounteredDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IsEwt).HasColumnName("IsEWT");
            entity.Property(e => e.IsVat).HasColumnName("IsVAT");
            entity.Property(e => e.NetPayable).HasColumnType("money");
            entity.Property(e => e.PaidAmount).HasColumnType("money");
            entity.Property(e => e.PaidDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Siamount)
                .HasColumnType("money")
                .HasColumnName("SIAmount");
            entity.Property(e => e.Sidate)
                .HasColumnType("datetime")
                .HasColumnName("SIDate");
            entity.Property(e => e.Sino)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SINo");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalSales).HasColumnType("money");
            entity.Property(e => e.Vatamount)
                .HasColumnType("money")
                .HasColumnName("VATAmount");
        });

        modelBuilder.Entity<PostingPeriod>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
        });

        modelBuilder.Entity<ProductReturn>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AccomplishedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Conclusion)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DateAccomplished).HasColumnType("datetime");
            entity.Property(e => e.DateDelivered).HasColumnType("datetime");
            entity.Property(e => e.DateReceived).HasColumnType("datetime");
            entity.Property(e => e.DateReturned).HasColumnType("datetime");
            entity.Property(e => e.DateTransfered).HasColumnType("datetime");
            entity.Property(e => e.DuringStoring)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FinalAction)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Findings)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.IsValidated).HasDefaultValue((short)0);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.OriginalQty).HasColumnType("money");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recommendation)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RetPcs).HasColumnType("money");
            entity.Property(e => e.RetQty).HasColumnType("money");
            entity.Property(e => e.ServedToGuest)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Step1)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Step2)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Step3)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Stockman)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TransID");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TransferTo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UponReceiving)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.Poyr, e.Pono });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.AttentionTo).HasMaxLength(100);
            entity.Property(e => e.ConfirmBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.Delivery)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.IsComplete).HasDefaultValue((short)0);
            entity.Property(e => e.NetDue).HasColumnType("money");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Potype)
                .HasMaxLength(50)
                .HasColumnName("POType");
            entity.Property(e => e.PurchaseId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PurchaseID");
            entity.Property(e => e.QuoteNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Rono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RONo");
            entity.Property(e => e.Royr).HasColumnName("ROYR");
            entity.Property(e => e.Rsdate)
                .HasMaxLength(50)
                .HasColumnName("RSDate");
            entity.Property(e => e.Rsno)
                .HasMaxLength(50)
                .HasColumnName("RSNo");
            entity.Property(e => e.SupplierAddress).HasMaxLength(200);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.Terms)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.VatexAmount)
                .HasColumnType("money")
                .HasColumnName("VATExAmount");
            entity.Property(e => e.Vatinclusive)
                .HasDefaultValue((short)0)
                .HasColumnName("VATInclusive");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseOrder)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK_PurchaseOrder_Suppliers1");
        });

        modelBuilder.Entity<PurchaseOrderDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.IsConfirm).HasDefaultValue((short)0);
            entity.Property(e => e.ItemCost).HasColumnType("money");
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LineRemarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(50)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Potype)
                .HasMaxLength(50)
                .HasColumnName("POType");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyConfirm).HasColumnType("money");
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.PurchaseOrder).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Poyr, d.Pono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PurchaseOrderDetails_PurchaseOrder");
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasKey(e => e.Rfqno);

            entity.Property(e => e.Rfqno)
                .ValueGeneratedNever()
                .HasColumnName("RFQNo");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Attention).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.Delivery)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.IsQuote).HasDefaultValue((short)0);
            entity.Property(e => e.IsRfq).HasColumnName("IsRFQ");
            entity.Property(e => e.IsWin).HasDefaultValue((short)0);
            entity.Property(e => e.LeadTime).HasMaxLength(50);
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.PaymentTerms).HasMaxLength(50);
            entity.Property(e => e.Price)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuoteId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("QuoteID");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RequestBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rfqdate)
                .HasColumnType("datetime")
                .HasColumnName("RFQDate");
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TelNo).HasMaxLength(50);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TransID");
            entity.Property(e => e.Validity).HasMaxLength(50);

            entity.HasOne(d => d.Cust).WithMany(p => p.Quotation)
                .HasForeignKey(d => d.CustId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quotation_CustomerInfo");
        });

        modelBuilder.Entity<QuotationDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(500);
            entity.Property(e => e.NetPrice)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.Qty)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.QuoteNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Rfqdate)
                .HasColumnType("datetime")
                .HasColumnName("RFQDate");
            entity.Property(e => e.Rfqno).HasColumnName("RFQNo");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.TotalCost)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TransID");
            entity.Property(e => e.UnitCost)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.UnitPrice)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.UoM)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.RfqnoNavigation).WithMany()
                .HasForeignKey(d => d.Rfqno)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QuotationDetails_Quotation");
        });

        modelBuilder.Entity<Receiving>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AccomplishedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Adjpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ClassType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Conclusion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DateAccomplished).HasColumnType("datetime");
            entity.Property(e => e.DateDelivered).HasColumnType("datetime");
            entity.Property(e => e.DateReceived).HasColumnType("datetime");
            entity.Property(e => e.DateReturned).HasColumnType("datetime");
            entity.Property(e => e.DateTransfered).HasColumnType("datetime");
            entity.Property(e => e.DeliveryNote)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryPersonel)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DuringStoring)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.FinalAction)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Findings)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.IsMm)
                .HasDefaultValue((short)0)
                .HasColumnName("IsMM");
            entity.Property(e => e.IsPick).HasDefaultValue((short)0);
            entity.Property(e => e.IsPosted).HasDefaultValue((short)1);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LotNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Mmdate)
                .HasColumnType("datetime")
                .HasColumnName("MMDate");
            entity.Property(e => e.NewLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NewLocationId).HasColumnName("NewLocationID");
            entity.Property(e => e.Observation)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.OriginalQty).HasColumnType("money");
            entity.Property(e => e.Outpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("OUTQty");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Poprice)
                .HasColumnType("money")
                .HasColumnName("POPrice");
            entity.Property(e => e.Poqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POQty");
            entity.Property(e => e.Prdpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Recommendation)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Recpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rejpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Retpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.ServedToGuest)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Step1)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Step2)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Step3)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stockman)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Totalwt)
                .HasColumnType("money")
                .HasColumnName("TOTALWT");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TransYear).HasDefaultValue(2025);
            entity.Property(e => e.TransferTo)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Transid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TRANSID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitValue)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.UponReceiving)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<RequestOrder>(entity =>
        {
            entity.HasKey(e => new { e.Royear, e.Rono });

            entity.Property(e => e.Royear).HasColumnName("ROYear");
            entity.Property(e => e.Rono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RONo");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.DateValidated).HasColumnType("datetime");
            entity.Property(e => e.Department)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ID");
            entity.Property(e => e.IsValidated).HasDefaultValue((short)0);
            entity.Property(e => e.Reference)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RequestBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.RequestTo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rodate)
                .HasColumnType("datetime")
                .HasColumnName("RODate");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RequestOrderDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.DailyConsumption).HasColumnType("money");
            entity.Property(e => e.DaysLastOrder).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DaysToDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DaysToLast).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DeliveryDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EndQty).HasColumnType("money");
            entity.Property(e => e.EndUom)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RequestQty).HasColumnType("money");
            entity.Property(e => e.RequestUom)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Rodate).HasColumnName("RODate");
            entity.Property(e => e.Rono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RONo");
            entity.Property(e => e.Royear).HasColumnName("ROYear");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
        });

        modelBuilder.Entity<Rfq>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("RFQ");

            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DateRequest).HasColumnType("datetime");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.ItemDescription)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.RequestBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Rfqno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RFQNo");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<SalesConso>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ActualDeposit).HasColumnType("money");
            entity.Property(e => e.Average).HasColumnType("money");
            entity.Property(e => e.BankDiff).HasColumnType("money");
            entity.Property(e => e.Bdocollect)
                .HasColumnType("money")
                .HasColumnName("BDOCollect");
            entity.Property(e => e.Bdocollection)
                .HasColumnType("money")
                .HasColumnName("BDOCollection");
            entity.Property(e => e.Bdopay)
                .HasColumnType("money")
                .HasColumnName("BDOPay");
            entity.Property(e => e.Bdopos)
                .HasColumnType("money")
                .HasColumnName("BDOPOS");
            entity.Property(e => e.Bdoterminal)
                .HasColumnType("money")
                .HasColumnName("BDOTerminal");
            entity.Property(e => e.CashDiff).HasColumnType("money");
            entity.Property(e => e.CashPos)
                .HasColumnType("money")
                .HasColumnName("CashPOS");
            entity.Property(e => e.Ccdiff)
                .HasColumnType("money")
                .HasColumnName("CCDiff");
            entity.Property(e => e.Ccpos)
                .HasColumnType("money")
                .HasColumnName("CCPOS");
            entity.Property(e => e.CollectionDiff).HasColumnType("money");
            entity.Property(e => e.Complementary).HasColumnType("money");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DatePosted).HasColumnType("datetime");
            entity.Property(e => e.DiffTotal).HasColumnType("money");
            entity.Property(e => e.DineInAmount).HasColumnType("money");
            entity.Property(e => e.DineOutAmount).HasColumnType("money");
            entity.Property(e => e.DiplomatVat).HasColumnType("money");
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.EpaymentDiff).HasColumnType("money");
            entity.Property(e => e.Gcash)
                .HasColumnType("money")
                .HasColumnName("GCASH");
            entity.Property(e => e.Gcashcollect)
                .HasColumnType("money")
                .HasColumnName("GCASHCollect");
            entity.Property(e => e.Gcredeem)
                .HasColumnType("money")
                .HasColumnName("GCRedeem");
            entity.Property(e => e.GiftCertificate).HasColumnType("money");
            entity.Property(e => e.GrabAmount).HasColumnType("money");
            entity.Property(e => e.GrabPay).HasColumnType("money");
            entity.Property(e => e.GrossSales).HasColumnType("money");
            entity.Property(e => e.GueastActual).HasColumnType("money");
            entity.Property(e => e.GuestPos)
                .HasColumnType("money")
                .HasColumnName("GuestPOS");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MandatedDiscounts).HasColumnType("money");
            entity.Property(e => e.Mbtccollection)
                .HasColumnType("money")
                .HasColumnName("MBTCCollection");
            entity.Property(e => e.Mbtcpos)
                .HasColumnType("money")
                .HasColumnName("MBTCPOS");
            entity.Property(e => e.Mbtcterminal)
                .HasColumnType("money")
                .HasColumnName("MBTCTerminal");
            entity.Property(e => e.Nadiscounts)
                .HasColumnType("money")
                .HasColumnName("NADiscounts");
            entity.Property(e => e.NetGross).HasColumnType("money");
            entity.Property(e => e.NewTotal).HasColumnType("money");
            entity.Property(e => e.NonPossales)
                .HasColumnType("money")
                .HasColumnName("NonPOSSales");
            entity.Property(e => e.OldTotal).HasColumnType("money");
            entity.Property(e => e.PayMaya).HasColumnType("money");
            entity.Property(e => e.PayMayaCollect).HasColumnType("money");
            entity.Property(e => e.PayMayaInvoice).HasColumnType("money");
            entity.Property(e => e.PromoDiscounts).HasColumnType("money");
            entity.Property(e => e.Refund).HasColumnType("money");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SalesDate).HasColumnType("datetime");
            entity.Property(e => e.SalesPos)
                .HasColumnType("money")
                .HasColumnName("SalesPOS");
            entity.Property(e => e.ServiceCharge).HasColumnType("money");
            entity.Property(e => e.Spdiscounts)
                .HasColumnType("money")
                .HasColumnName("SPDiscounts");
            entity.Property(e => e.ThermalBag).HasColumnType("money");
            entity.Property(e => e.TotalActualCollections).HasColumnType("money");
            entity.Property(e => e.TotalSales).HasColumnType("money");
            entity.Property(e => e.Vat)
                .HasColumnType("money")
                .HasColumnName("VAT");
            entity.Property(e => e.VatDeductions).HasColumnType("money");
            entity.Property(e => e.VatExSales).HasColumnType("money");
            entity.Property(e => e.VatSales).HasColumnType("money");
        });

        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.Sono });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONo");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.PlateNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Podate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PODate");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.PricingDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.ShipToAddress).HasMaxLength(200);
            entity.Property(e => e.ShipToId).HasColumnName("ShipToID");
            entity.Property(e => e.ShipToName).HasMaxLength(200);
            entity.Property(e => e.Sodate)
                .HasColumnType("datetime")
                .HasColumnName("SODate");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalValue).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TransID");

            entity.HasOne(d => d.Cust).WithMany(p => p.SalesOrder)
                .HasForeignKey(d => d.CustId)
                .HasConstraintName("FK_SalesOrder_CustomerInfo");
        });

        modelBuilder.Entity<SalesOrderDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.ShipToAddress).HasMaxLength(200);
            entity.Property(e => e.ShipToId).HasColumnName("ShipToID");
            entity.Property(e => e.ShipToName).HasMaxLength(100);
            entity.Property(e => e.Sodate)
                .HasColumnType("datetime")
                .HasColumnName("SODate");
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TransID");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UoM)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.SalesOrder).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Sono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SalesOrderDetails_SalesOrder1");
        });

        modelBuilder.Entity<SalesPersonel>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.SalesId)
                .ValueGeneratedOnAdd()
                .HasColumnName("SalesID");
            entity.Property(e => e.SalesName).HasMaxLength(100);
            entity.Property(e => e.SalesType).HasMaxLength(50);
            entity.Property(e => e.TelNo).HasMaxLength(50);
        });

        modelBuilder.Entity<SalesTransaction>(entity =>
        {
            entity.HasKey(e => new { e.InvoiceNo, e.CustomerId });

            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.VatAmount).HasColumnType("money");
        });

        modelBuilder.Entity<SalesTransactionDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LocationName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
        });

        modelBuilder.Entity<StationClass>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StationDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adjpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ApprovedDate).HasColumnType("datetime");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Begpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Bpdrpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("BPDRPCS");
            entity.Property(e => e.Bpdrqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("BPDRQTY");
            entity.Property(e => e.Classification)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLASSIFICATION");
            entity.Property(e => e.Classtype)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("classtype");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.DeliveryNote)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Emppcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("EMPPCS");
            entity.Property(e => e.Empqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("EMPQTY");
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.IsApproved).HasDefaultValue((short)0);
            entity.Property(e => e.IsPosted).HasDefaultValue((short)1);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LotNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NewLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NewLocationId).HasColumnName("NewLocationID");
            entity.Property(e => e.Outpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POKey");
            entity.Property(e => e.Poprice)
                .HasColumnType("money")
                .HasColumnName("POPrice");
            entity.Property(e => e.Poqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POQty");
            entity.Property(e => e.Prdpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Recpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rejpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Retpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.Stationpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STATIONPCS");
            entity.Property(e => e.Stationqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STATIONQTY");
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.Totalpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TransYear).HasDefaultValue(2025);
            entity.Property(e => e.Transid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TRANSID");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitValue)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.Varpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");

            entity.HasOne(d => d.CustomerPo).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Sono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_StationDetails_CustomerPO");
        });

        modelBuilder.Entity<StorageLocation>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocationId)
                .ValueGeneratedOnAdd()
                .HasColumnName("LocationID");
        });

        modelBuilder.Entity<StoreDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adjpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Classification)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLASSIFICATION");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryNote)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsPosted).HasDefaultValue((short)1);
            entity.Property(e => e.Isvalidated)
                .HasDefaultValue((short)0)
                .HasColumnName("ISVALIDATED");
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LotNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NewLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NewLocationId).HasColumnName("NewLocationID");
            entity.Property(e => e.Outpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POKey");
            entity.Property(e => e.Poprice)
                .HasColumnType("money")
                .HasColumnName("POPrice");
            entity.Property(e => e.Poqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POQty");
            entity.Property(e => e.Prdpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Recpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rejpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Retpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.Thawpcs)
                .HasColumnType("money")
                .HasColumnName("THAWPCS");
            entity.Property(e => e.Thawqty)
                .HasColumnType("money")
                .HasColumnName("THAWQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TransYear).HasDefaultValue(2025);
            entity.Property(e => e.Transid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TRANSID");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitValue)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.Validatedby)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("VALIDATEDBY");
            entity.Property(e => e.Validateddate)
                .HasColumnType("datetime")
                .HasColumnName("VALIDATEDDATE");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");

            entity.HasOne(d => d.CustomerPo).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Sono })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_StoreDetails_CustomerPO");
        });

        modelBuilder.Entity<StoreInventory>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryNote)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LotNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NewLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NewLocationId).HasColumnName("NewLocationID");
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Poprice)
                .HasColumnType("money")
                .HasColumnName("POPrice");
            entity.Property(e => e.Poqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Transid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TRANSID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitValue).HasColumnType("money");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<Suppliers>(entity =>
        {
            entity.HasKey(e => e.SupplierId);

            entity.Property(e => e.SupplierId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.AccountName).HasMaxLength(100);
            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.Atcid)
                .HasMaxLength(50)
                .HasColumnName("ATCID");
            entity.Property(e => e.BankAddress).HasMaxLength(100);
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.City).HasMaxLength(250);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CountryCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CountryName).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreditLimit).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DeliverySchedule).HasMaxLength(50);
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.EmailAddress).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue((short)0);
            entity.Property(e => e.IsExempt).HasDefaultValue((short)0);
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.OfficeAddress).HasMaxLength(250);
            entity.Property(e => e.OfficeFaxNo).HasMaxLength(50);
            entity.Property(e => e.OfficeTelNo).HasMaxLength(50);
            entity.Property(e => e.PaymentSchedule).HasMaxLength(100);
            entity.Property(e => e.PaymentType).HasMaxLength(100);
            entity.Property(e => e.PlantAddress).HasMaxLength(250);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.SupplierType).HasDefaultValue((short)0);
            entity.Property(e => e.TradeName).HasMaxLength(100);
        });

        modelBuilder.Entity<Sysaccount>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("sysaccount");

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Designation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.FullName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsAr).HasColumnName("IsAR");
            entity.Property(e => e.IsAranalysis).HasColumnName("IsARAnalysis");
            entity.Property(e => e.IsBom).HasColumnName("IsBOM");
            entity.Property(e => e.IsDrsummary).HasColumnName("IsDRSummary");
            entity.Property(e => e.IsExpenseByGl).HasColumnName("IsExpenseByGL");
            entity.Property(e => e.IsGlaccounts).HasColumnName("IsGLAccounts");
            entity.Property(e => e.IsKitchenHead).HasDefaultValue((short)0);
            entity.Property(e => e.IsPowerUser).HasDefaultValue((short)0);
            entity.Property(e => e.IsSisummary).HasColumnName("IsSISummary");
            entity.Property(e => e.IsSoa).HasColumnName("IsSOA");
            entity.Property(e => e.IsStoreHead).HasDefaultValue((short)0);
            entity.Property(e => e.IsStoreInventory)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.IsStoreUser).HasDefaultValue((short)0);
            entity.Property(e => e.IsVatpurchases).HasColumnName("IsVATPurchases");
            entity.Property(e => e.IsVatsales).HasColumnName("IsVATSales");
            entity.Property(e => e.IsViewRfq).HasColumnName("IsViewRFQ");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestGroup)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RequestId)
                .HasDefaultValue((short)0)
                .HasColumnName("RequestID");
            entity.Property(e => e.UserId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UserID");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Syslogs>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("syslogs");

            entity.Property(e => e.ActionTaken).HasMaxLength(500);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FormName).HasMaxLength(50);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ID");
            entity.Property(e => e.Modules).HasMaxLength(50);
            entity.Property(e => e.Terminal).HasMaxLength(50);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransTime).HasColumnType("datetime");
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.Version).HasMaxLength(50);
        });

        modelBuilder.Entity<SystemVersion>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Modules)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.V1)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.V2)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.V3)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<TempAging>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Currentamount)
                .HasColumnType("money")
                .HasColumnName("currentamount");
            entity.Property(e => e.Customername).HasMaxLength(100);
            entity.Property(e => e.Day15)
                .HasColumnType("money")
                .HasColumnName("day15");
            entity.Property(e => e.Day30)
                .HasColumnType("money")
                .HasColumnName("day30");
            entity.Property(e => e.Day45)
                .HasColumnType("money")
                .HasColumnName("day45");
            entity.Property(e => e.Day60)
                .HasColumnType("money")
                .HasColumnName("day60");
            entity.Property(e => e.Day7)
                .HasColumnType("money")
                .HasColumnName("day7");
            entity.Property(e => e.Openamount)
                .HasColumnType("money")
                .HasColumnName("openamount");
            entity.Property(e => e.Over60)
                .HasColumnType("money")
                .HasColumnName("over60");
            entity.Property(e => e.Over90)
                .HasColumnType("money")
                .HasColumnName("over90");
            entity.Property(e => e.Terminal).HasMaxLength(50);
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(10, 0)")
                .HasColumnName("TransID");
        });

        modelBuilder.Entity<TempBankStatement>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GLNo");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Interest).HasColumnType("money");
            entity.Property(e => e.OpeningBal).HasColumnType("money");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<TempDeliveryDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Unit2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UnitValue).HasColumnType("money");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<TempInventory>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Actualpcs)
                .HasColumnType("money")
                .HasColumnName("ACTUALPCS");
            entity.Property(e => e.Adjpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balancepcs)
                .HasColumnType("money")
                .HasColumnName("BALANCEPCS");
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Bpdrpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("BPDRPCS");
            entity.Property(e => e.Bpdrqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("BPDRQTY");
            entity.Property(e => e.Custid).HasColumnName("CUSTID");
            entity.Property(e => e.Customername)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CUSTOMERNAME");
            entity.Property(e => e.Emppcs)
                .HasColumnType("money")
                .HasColumnName("EMPPCS");
            entity.Property(e => e.Empqty)
                .HasColumnType("money")
                .HasColumnName("EMPQTY");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Outpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("PRDQTY");
            entity.Property(e => e.Recpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Rejpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("RETQTY");
            entity.Property(e => e.Soldpcs)
                .HasColumnType("money")
                .HasColumnName("SOLDPCS");
            entity.Property(e => e.Soldqty)
                .HasColumnType("money")
                .HasColumnName("SOLDQTY");
            entity.Property(e => e.Unit1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Unit2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Variancepcs)
                .HasColumnType("money")
                .HasColumnName("VARIANCEPCS");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<TempOrderSummary>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Branch1).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch10).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch11).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch12).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch2).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch3).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch4).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch5).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch6).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch7).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch8).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch9).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CurrentUser)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Terminal)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UoM>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EditBy)
                .HasMaxLength(100)
                .HasColumnName("EditBY");
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.UnitCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UnitID");
            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UnitValue).HasColumnType("money");
        });

        modelBuilder.Entity<ViewBankAccounts>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewBankAccounts");

            entity.Property(e => e.AccountId)
                .ValueGeneratedOnAdd()
                .HasColumnName("AccountID");
            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.BankCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BankId).HasColumnName("BankID");
            entity.Property(e => e.BankInfo).HasMaxLength(151);
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
        });

        modelBuilder.Entity<ViewBankStatement>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewBankStatement");

            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BankId).HasColumnName("BankID");
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.CheckAmount).HasColumnType("money");
            entity.Property(e => e.CheckDate).HasColumnType("datetime");
            entity.Property(e => e.CheckNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Interest).HasColumnType("money");
            entity.Property(e => e.OpenBalance).HasColumnType("money");
            entity.Property(e => e.PaymentId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PaymentID");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
        });

        modelBuilder.Entity<ViewBankStatementSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewBankStatementSummary");

            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Interest).HasColumnType("money");
            entity.Property(e => e.OpenBalance).HasColumnType("money");
        });

        modelBuilder.Entity<ViewBomprinting>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewBOMPrinting");

            entity.Property(e => e.Fcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FCode");
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.ProductionDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ViewBomsummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewBOMSummary");

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ViewCollection>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCollection");

            entity.Property(e => e.BankBranch).HasMaxLength(50);
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.CheckAmount).HasColumnType("money");
            entity.Property(e => e.CheckDate).HasMaxLength(50);
            entity.Property(e => e.CheckNo).HasMaxLength(50);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CollectedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CollectedDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentType).HasMaxLength(50);
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.TotalAdjustment).HasColumnType("money");
            entity.Property(e => e.TotalBalance).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalTax).HasColumnType("money");
            entity.Property(e => e.Totalamountpaid)
                .HasColumnType("money")
                .HasColumnName("totalamountpaid");
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
        });

        modelBuilder.Entity<ViewCollectionDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCollectionDetails");

            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.AmountDue).HasColumnType("money");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BankBranch).HasMaxLength(50);
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.BankName2)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CheckAmount).HasColumnType("money");
            entity.Property(e => e.CheckDate).HasMaxLength(50);
            entity.Property(e => e.CheckDate2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CheckNo).HasMaxLength(50);
            entity.Property(e => e.CheckNo2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CollectedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CollectedDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Drsidate)
                .HasColumnType("datetime")
                .HasColumnName("DRSIDate");
            entity.Property(e => e.Drsino)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DRSINo");
            entity.Property(e => e.Drsitype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DRSIType");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.LineRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentType).HasMaxLength(50);
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.TotalAdjustment).HasColumnType("money");
            entity.Property(e => e.TotalBalance).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalTax).HasColumnType("money");
            entity.Property(e => e.Totalamountpaid)
                .HasColumnType("money")
                .HasColumnName("totalamountpaid");
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
        });

        modelBuilder.Entity<ViewConsolidatedSales>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewConsolidatedSales");

            entity.Property(e => e.ActualDeposit).HasColumnType("money");
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Average).HasColumnType("money");
            entity.Property(e => e.BankDiff).HasColumnType("money");
            entity.Property(e => e.Bdocollect)
                .HasColumnType("money")
                .HasColumnName("BDOCollect");
            entity.Property(e => e.Bdocollection)
                .HasColumnType("money")
                .HasColumnName("BDOCollection");
            entity.Property(e => e.Bdopay)
                .HasColumnType("money")
                .HasColumnName("BDOPay");
            entity.Property(e => e.Bdopos)
                .HasColumnType("money")
                .HasColumnName("BDOPOS");
            entity.Property(e => e.Bdoterminal)
                .HasColumnType("money")
                .HasColumnName("BDOTerminal");
            entity.Property(e => e.CashDiff).HasColumnType("money");
            entity.Property(e => e.CashPos)
                .HasColumnType("money")
                .HasColumnName("CashPOS");
            entity.Property(e => e.Ccdiff)
                .HasColumnType("money")
                .HasColumnName("CCDiff");
            entity.Property(e => e.Ccpos)
                .HasColumnType("money")
                .HasColumnName("CCPOS");
            entity.Property(e => e.CollectionDiff).HasColumnType("money");
            entity.Property(e => e.Complementary).HasColumnType("money");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.CustomerNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DatePosted).HasColumnType("datetime");
            entity.Property(e => e.DiffTotal).HasColumnType("money");
            entity.Property(e => e.DineInAmount).HasColumnType("money");
            entity.Property(e => e.DineOutAmount).HasColumnType("money");
            entity.Property(e => e.DiplomatVat).HasColumnType("money");
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.EpaymentDiff).HasColumnType("money");
            entity.Property(e => e.Gcash)
                .HasColumnType("money")
                .HasColumnName("GCASH");
            entity.Property(e => e.Gcashcollect)
                .HasColumnType("money")
                .HasColumnName("GCASHCollect");
            entity.Property(e => e.Gcredeem)
                .HasColumnType("money")
                .HasColumnName("GCRedeem");
            entity.Property(e => e.GiftCertificate).HasColumnType("money");
            entity.Property(e => e.GrabAmount).HasColumnType("money");
            entity.Property(e => e.GrabPay).HasColumnType("money");
            entity.Property(e => e.GrossSales).HasColumnType("money");
            entity.Property(e => e.GueastActual).HasColumnType("money");
            entity.Property(e => e.GuestPos)
                .HasColumnType("money")
                .HasColumnName("GuestPOS");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MandatedDiscounts).HasColumnType("money");
            entity.Property(e => e.Mbtccollection)
                .HasColumnType("money")
                .HasColumnName("MBTCCollection");
            entity.Property(e => e.Mbtcpos)
                .HasColumnType("money")
                .HasColumnName("MBTCPOS");
            entity.Property(e => e.Mbtcterminal)
                .HasColumnType("money")
                .HasColumnName("MBTCTerminal");
            entity.Property(e => e.Nadiscounts)
                .HasColumnType("money")
                .HasColumnName("NADiscounts");
            entity.Property(e => e.NetGross).HasColumnType("money");
            entity.Property(e => e.NewTotal).HasColumnType("money");
            entity.Property(e => e.NonPossales)
                .HasColumnType("money")
                .HasColumnName("NonPOSSales");
            entity.Property(e => e.OldTotal).HasColumnType("money");
            entity.Property(e => e.PayMaya).HasColumnType("money");
            entity.Property(e => e.PayMayaCollect).HasColumnType("money");
            entity.Property(e => e.PayMayaInvoice).HasColumnType("money");
            entity.Property(e => e.PromoDiscounts).HasColumnType("money");
            entity.Property(e => e.Refund).HasColumnType("money");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SalesDate).HasColumnType("datetime");
            entity.Property(e => e.SalesPos)
                .HasColumnType("money")
                .HasColumnName("SalesPOS");
            entity.Property(e => e.ServiceCharge).HasColumnType("money");
            entity.Property(e => e.Spdiscounts)
                .HasColumnType("money")
                .HasColumnName("SPDiscounts");
            entity.Property(e => e.ThermalBag).HasColumnType("money");
            entity.Property(e => e.TotalActualCollections).HasColumnType("money");
            entity.Property(e => e.TotalSales).HasColumnType("money");
            entity.Property(e => e.Vat)
                .HasColumnType("money")
                .HasColumnName("VAT");
            entity.Property(e => e.VatDeductions).HasColumnType("money");
            entity.Property(e => e.VatExSales).HasColumnType("money");
            entity.Property(e => e.VatSales).HasColumnType("money");
        });

        modelBuilder.Entity<ViewCustomerAging>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerAging");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.Pono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PONO");
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.SalesId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.Sono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SONO");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalWt).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.VatAmount).HasColumnType("money");
        });

        modelBuilder.Entity<ViewCustomerDeliverySummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerDeliverySummary");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONO");
        });

        modelBuilder.Entity<ViewCustomerInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerInfo");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.AreaName).HasMaxLength(50);
            entity.Property(e => e.BillToPartyAddress).HasMaxLength(200);
            entity.Property(e => e.BillToPartyId).HasColumnName("BillToPartyID");
            entity.Property(e => e.BillToPartyName).HasMaxLength(200);
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CategoryName).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CollectionAddress).HasMaxLength(100);
            entity.Property(e => e.CollectionSchedule).HasMaxLength(50);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CountryCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CountryName).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CreditLimit).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.CustomerNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.Discounts).HasColumnType("money");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.OfficeFaxNo).HasMaxLength(50);
            entity.Property(e => e.OfficeMobileNo).HasMaxLength(50);
            entity.Property(e => e.OfficeTelNo).HasMaxLength(50);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.TelNo).HasMaxLength(50);
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.Vatno)
                .HasMaxLength(50)
                .HasColumnName("VATNo");
        });

        modelBuilder.Entity<ViewCustomerOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerOrder");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.Adjustment2).HasColumnType("money");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DateCountered).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.DispatchedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DriverName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.PaymentRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PlateNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PONO");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QuoteNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.Sono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SONO");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalWt).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.VatAmount).HasColumnType("money");
            entity.Property(e => e.Vatno)
                .HasMaxLength(50)
                .HasColumnName("VATNo");
            entity.Property(e => e.Vattype).HasColumnName("VATType");
        });

        modelBuilder.Entity<ViewCustomerOrderDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerOrderDetails");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.Adjustment2).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DateCountered).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.DispatchedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DriverName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LineRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.OrderQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PaymentRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PlateNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.QuoteNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONO");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalPrice).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalWt).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.VatAmount).HasColumnType("money");
            entity.Property(e => e.Vatno)
                .HasMaxLength(50)
                .HasColumnName("VATNo");
            entity.Property(e => e.Vattype).HasColumnName("VATType");
        });

        modelBuilder.Entity<ViewCustomerOrderDetails2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerOrderDetails2");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.Adjustment2).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DateCountered).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.DispatchedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DriverName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LineRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PaymentRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PlateNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.QuoteNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONO");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalPrice).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalWt).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TradeName).HasMaxLength(200);
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.VatAmount).HasColumnType("money");
            entity.Property(e => e.Vatno)
                .HasMaxLength(50)
                .HasColumnName("VATNo");
            entity.Property(e => e.Vattype).HasColumnName("VATType");
        });

        modelBuilder.Entity<ViewCustomerPaymentLedger>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerPaymentLedger");

            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.VatAmount).HasColumnType("money");
        });

        modelBuilder.Entity<ViewCustomerPaymentSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerPaymentSummary");

            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.AmountDue).HasColumnType("money");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.Drsino)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DRSINo");
            entity.Property(e => e.Drsitype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DRSIType");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
        });

        modelBuilder.Entity<ViewCustomerPo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerPO");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.BusinessStyle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ConfirmBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.CustomerNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Jono)
                .HasMaxLength(50)
                .HasColumnName("JONo");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.ValidateBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");
            entity.Property(e => e.Vatno)
                .HasMaxLength(50)
                .HasColumnName("VATNo");
        });

        modelBuilder.Entity<ViewCustomerPodetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerPODetails");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Balance).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ConfirmBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.CustomerNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DaysLast).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Ending).HasColumnType("money");
            entity.Property(e => e.Jono)
                .HasMaxLength(50)
                .HasColumnName("JONo");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.Usage).HasColumnType("money");
            entity.Property(e => e.ValidateBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ViewCustomerPomonitoring>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewCustomerPOMonitoring");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Balance).HasColumnType("numeric(23, 4)");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ConfirmBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Jono)
                .HasMaxLength(50)
                .HasColumnName("JONo");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.QtyDel).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.ValidateBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ViewDeliveryOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewDeliveryOrder");

            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.QtyWtStore).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONO");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewDetailsSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewDetailsSummary");

            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Sono).HasColumnName("SONo");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Unit2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
        });

        modelBuilder.Entity<ViewExpense>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewExpense");

            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AuditedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.CheckedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ChequeDate).HasColumnType("datetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CostCenter)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Drno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("DRNo");
            entity.Property(e => e.ExpenseDate).HasColumnType("datetime");
            entity.Property(e => e.ExpenseId)
                .ValueGeneratedOnAdd()
                .HasColumnName("ExpenseID");
            entity.Property(e => e.ExpenseMonth)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ExpenseNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ExpenseType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IsWithOr).HasColumnName("IsWithOR");
            entity.Property(e => e.PayeeName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PaymentType).HasMaxLength(100);
            entity.Property(e => e.PostedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RecordedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCredit).HasColumnType("money");
            entity.Property(e => e.TotalDebit).HasColumnType("money");
            entity.Property(e => e.UserId)
                .HasMaxLength(25)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<ViewExpenseDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewExpenseDetails");

            entity.Property(e => e.Account).HasMaxLength(100);
            entity.Property(e => e.ActualDateFrom).HasColumnType("datetime");
            entity.Property(e => e.ActualDateTo).HasColumnType("datetime");
            entity.Property(e => e.Amount).HasColumnType("money");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AuditedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BankAccountId).HasColumnName("BankAccountID");
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.CheckedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ChequeDate).HasColumnType("datetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CostCenter)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.CreditLimit).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CreditTerms).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Drno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("DRNo");
            entity.Property(e => e.ExpenseDate).HasColumnType("datetime");
            entity.Property(e => e.ExpenseId).HasColumnName("ExpenseID");
            entity.Property(e => e.ExpenseMonth)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ExpenseNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExpenseType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InvoiceNo).HasMaxLength(30);
            entity.Property(e => e.IsVat).HasColumnName("IsVAT");
            entity.Property(e => e.IsWithOr).HasColumnName("IsWithOR");
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.OfficeAddress).HasMaxLength(250);
            entity.Property(e => e.Orprdate)
                .HasColumnType("datetime")
                .HasColumnName("ORPRDate");
            entity.Property(e => e.Orprno)
                .HasMaxLength(50)
                .HasColumnName("ORPRNo");
            entity.Property(e => e.PayeeName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PONo");
            entity.Property(e => e.PostedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RecordedBy)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Remarks).HasMaxLength(250);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCredit).HasColumnType("money");
            entity.Property(e => e.TotalDebit).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UserId)
                .HasMaxLength(25)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<ViewMaterialInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewMaterialInfo");

            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CostPrice).HasColumnType("money");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialId).ValueGeneratedOnAdd();
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialSpecs).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinOrder).HasMaxLength(50);
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Origin).HasMaxLength(50);
            entity.Property(e => e.PackType).HasMaxLength(50);
            entity.Property(e => e.PurchasePrice).HasColumnType("money");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SellingPrice).HasColumnType("money");
            entity.Property(e => e.ShelfLife).HasMaxLength(50);
            entity.Property(e => e.SpassNo).HasMaxLength(50);
            entity.Property(e => e.StandardPrice).HasColumnType("money");
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StoreType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ViewMenuTemplate>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewMenuTemplate");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Srp)
                .HasColumnType("money")
                .HasColumnName("SRP");
            entity.Property(e => e.StoreType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ViewMonthlySales>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewMonthlySales");

            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.SalesPos)
                .HasColumnType("money")
                .HasColumnName("SalesPOS");
        });

        modelBuilder.Entity<ViewPaymentSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPaymentSummary");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
        });

        modelBuilder.Entity<ViewPoitemsDelivered>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPOItemsDelivered");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewPoreceivingSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPOReceivingSummary");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewPostInvoice>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPostInvoice");

            entity.Property(e => e.Adjustment).HasColumnType("money");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BankName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CheckNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CounteredDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Ewt)
                .HasColumnType("money")
                .HasColumnName("EWT");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IsEwt).HasColumnName("IsEWT");
            entity.Property(e => e.IsVat).HasColumnName("IsVAT");
            entity.Property(e => e.NetPayable).HasColumnType("money");
            entity.Property(e => e.OfficeAddress).HasMaxLength(100);
            entity.Property(e => e.PaidAmount).HasColumnType("money");
            entity.Property(e => e.PaidDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Siamount)
                .HasColumnType("money")
                .HasColumnName("SIAmount");
            entity.Property(e => e.Sidate)
                .HasColumnType("datetime")
                .HasColumnName("SIDate");
            entity.Property(e => e.Sino)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SINo");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.TotalSales).HasColumnType("money");
            entity.Property(e => e.Vatamount)
                .HasColumnType("money")
                .HasColumnName("VATAmount");
        });

        modelBuilder.Entity<ViewPostInvoiceSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPostInvoiceSummary");

            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.NetPayable).HasColumnType("money");
            entity.Property(e => e.Pokey)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono).HasColumnName("PONo");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.Siamount)
                .HasColumnType("money")
                .HasColumnName("SIAmount");
            entity.Property(e => e.Sidate)
                .HasColumnType("datetime")
                .HasColumnName("SIDate");
            entity.Property(e => e.Sino)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SINo");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.TotalSales).HasColumnType("money");
            entity.Property(e => e.Vatamount)
                .HasColumnType("money")
                .HasColumnName("VATAmount");
        });

        modelBuilder.Entity<ViewPostPayments>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPostPayments");

            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
        });

        modelBuilder.Entity<ViewProductReturn>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewProductReturn");

            entity.Property(e => e.AccomplishedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Conclusion)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DateAccomplished).HasColumnType("datetime");
            entity.Property(e => e.DateDelivered).HasColumnType("datetime");
            entity.Property(e => e.DateReceived).HasColumnType("datetime");
            entity.Property(e => e.DateReturned).HasColumnType("datetime");
            entity.Property(e => e.DateTransfered).HasColumnType("datetime");
            entity.Property(e => e.DuringStoring)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FinalAction)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Findings)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.OriginalQty).HasColumnType("money");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recommendation)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RetPcs).HasColumnType("money");
            entity.Property(e => e.RetQty).HasColumnType("money");
            entity.Property(e => e.ServedToGuest)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Step1)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Step2)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Step3)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Stockman)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransId).HasColumnName("TransID");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TransferTo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UponReceiving)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ValidatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ViewProductionItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewProductionItem");

            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialId).ValueGeneratedOnAdd();
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialSpecs).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaterialTypeCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewPurchaseDelivery>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPurchaseDelivery");

            entity.Property(e => e.AccountName).HasMaxLength(100);
            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.AttentionTo).HasMaxLength(100);
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.City).HasMaxLength(250);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.Delivery)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.ItemCost).HasColumnType("money");
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.NetDue).HasColumnType("money");
            entity.Property(e => e.OfficeAddress).HasMaxLength(250);
            entity.Property(e => e.OfficeFaxNo).HasMaxLength(50);
            entity.Property(e => e.OfficeTelNo).HasMaxLength(50);
            entity.Property(e => e.PlantAddress).HasMaxLength(250);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Potype)
                .HasMaxLength(50)
                .HasColumnName("POType");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.PurchaseId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PurchaseID");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Rsdate)
                .HasMaxLength(50)
                .HasColumnName("RSDate");
            entity.Property(e => e.Rsno)
                .HasMaxLength(50)
                .HasColumnName("RSNo");
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.Terms)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ToDeliver).HasColumnType("money");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.VatexAmount)
                .HasColumnType("money")
                .HasColumnName("VATExAmount");
            entity.Property(e => e.Vatinclusive).HasColumnName("VATInclusive");
        });

        modelBuilder.Entity<ViewPurchaseMonitoring>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPurchaseMonitoring");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.PurchaseId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PurchaseID");
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.ToDeliver).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("money");
        });

        modelBuilder.Entity<ViewPurchaseOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPurchaseOrder");

            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.AttentionTo).HasMaxLength(100);
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.City).HasMaxLength(250);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.Delivery)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.NetDue).HasColumnType("money");
            entity.Property(e => e.OfficeAddress).HasMaxLength(250);
            entity.Property(e => e.PlantAddress).HasMaxLength(250);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Potype)
                .HasMaxLength(50)
                .HasColumnName("POType");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.PurchaseId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PurchaseID");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Rsdate)
                .HasMaxLength(50)
                .HasColumnName("RSDate");
            entity.Property(e => e.Rsno)
                .HasMaxLength(50)
                .HasColumnName("RSNo");
            entity.Property(e => e.SearchKey).HasMaxLength(113);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.Terms)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.VatexAmount)
                .HasColumnType("money")
                .HasColumnName("VATExAmount");
            entity.Property(e => e.Vatinclusive).HasColumnName("VATInclusive");
        });

        modelBuilder.Entity<ViewPurchaseOrderDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewPurchaseOrderDetails");

            entity.Property(e => e.AccountName).HasMaxLength(100);
            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.AttentionTo).HasMaxLength(100);
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.City).HasMaxLength(250);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliverTo).HasMaxLength(100);
            entity.Property(e => e.Delivery)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.ItemCost).HasColumnType("money");
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.NetDue).HasColumnType("money");
            entity.Property(e => e.OfficeAddress).HasMaxLength(250);
            entity.Property(e => e.OfficeFaxNo).HasMaxLength(50);
            entity.Property(e => e.OfficeTelNo).HasMaxLength(50);
            entity.Property(e => e.PlantAddress).HasMaxLength(250);
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Pono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PONO");
            entity.Property(e => e.Potype)
                .HasMaxLength(50)
                .HasColumnName("POType");
            entity.Property(e => e.Poyr).HasColumnName("POYr");
            entity.Property(e => e.PurchaseId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PurchaseID");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.RequestBy).HasMaxLength(100);
            entity.Property(e => e.Rsdate)
                .HasMaxLength(50)
                .HasColumnName("RSDate");
            entity.Property(e => e.Rsno)
                .HasMaxLength(50)
                .HasColumnName("RSNo");
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.SupplierTin)
                .HasMaxLength(50)
                .HasColumnName("SupplierTIN");
            entity.Property(e => e.Terms)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ToDeliver).HasColumnType("money");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.VatexAmount)
                .HasColumnType("money")
                .HasColumnName("VATExAmount");
            entity.Property(e => e.Vatinclusive).HasColumnName("VATInclusive");
        });

        modelBuilder.Entity<ViewQuotation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewQuotation");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Attention).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.Delivery)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.IsRfq).HasColumnName("IsRFQ");
            entity.Property(e => e.ItemNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LeadTime).HasMaxLength(50);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MobileNo).HasMaxLength(50);
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.NetPrice).HasColumnType("money");
            entity.Property(e => e.PaymentTerms).HasMaxLength(50);
            entity.Property(e => e.Price)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.QuoteId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("QuoteID");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RequestBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rfqdate)
                .HasColumnType("datetime")
                .HasColumnName("RFQDate");
            entity.Property(e => e.Rfqno).HasColumnName("RFQNo");
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TelNo).HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransId)
                .ValueGeneratedOnAdd()
                .HasColumnName("TransID");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UoM)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Validity).HasMaxLength(50);
        });

        modelBuilder.Entity<ViewReceiving>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewReceiving");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ClassType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryNote)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryPersonel)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.Expr1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsMm).HasColumnName("IsMM");
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LotNo).HasColumnType("datetime");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Mmdate)
                .HasColumnType("datetime")
                .HasColumnName("MMDate");
            entity.Property(e => e.NewLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NewLocationId).HasColumnName("NewLocationID");
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Poprice)
                .HasColumnType("money")
                .HasColumnName("POPrice");
            entity.Property(e => e.Poqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Totalwt)
                .HasColumnType("money")
                .HasColumnName("TOTALWT");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Transid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TRANSID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitValue).HasColumnType("money");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewReceivingInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewReceivingInventory");

            entity.Property(e => e.Balance).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDqty");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
        });

        modelBuilder.Entity<ViewReceivingSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewReceivingSummary");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewReceivingSummaryByBatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewReceivingSummaryByBatch");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewReceivingSummaryByLocation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewReceivingSummaryByLocation");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewReceivingSummaryByLocationBatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewReceivingSummaryByLocationBatch");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewRequestOrderDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewRequestOrderDetails");

            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DailyConsumption).HasColumnType("money");
            entity.Property(e => e.DateValidated).HasColumnType("datetime");
            entity.Property(e => e.DaysLastOrder).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DaysToDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DaysToLast).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DeliveryDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EndQty).HasColumnType("money");
            entity.Property(e => e.EndUom)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Id)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ID");
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Reference)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RequestBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.RequestQty).HasColumnType("money");
            entity.Property(e => e.RequestTo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestUom)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Rodate)
                .HasColumnType("datetime")
                .HasColumnName("RODate");
            entity.Property(e => e.Rono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RONo");
            entity.Property(e => e.Royear).HasColumnName("ROYear");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.ValidatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ViewRunningInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewRunningInventory");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BalancePcs).HasColumnType("money");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SolInPcs).HasColumnType("money");
            entity.Property(e => e.SoldQty).HasColumnType("money");
            entity.Property(e => e.SoldQtyWt).HasColumnType("money");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewRunningInventoryByBatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewRunningInventoryByBatch");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BalancePcs).HasColumnType("money");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Soldqty)
                .HasColumnType("money")
                .HasColumnName("SOLDQty");
            entity.Property(e => e.Soldqtywt)
                .HasColumnType("money")
                .HasColumnName("soldqtywt");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewRunningInventoryByLocation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewRunningInventoryByLocation");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BalancePcs).HasColumnType("money");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SolInPcs).HasColumnType("money");
            entity.Property(e => e.SoldQty).HasColumnType("money");
            entity.Property(e => e.SoldQtyWt).HasColumnType("money");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewRunningInventoryByLocationBatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewRunningInventoryByLocationBatch");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BalancePcs).HasColumnType("money");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ExpDate).HasColumnType("datetime");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.MaxLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.MinLevel).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OrderUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQty");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SolInPcs).HasColumnType("money");
            entity.Property(e => e.SoldQty).HasColumnType("money");
            entity.Property(e => e.SoldQtyWt).HasColumnType("money");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewSalesOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewSalesOrder");

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.PackSize).HasMaxLength(50);
            entity.Property(e => e.PlateNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Podate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PODate");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.PricingDate).HasColumnType("datetime");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.SalesId).HasColumnName("SalesID");
            entity.Property(e => e.SalesPersonel).HasMaxLength(100);
            entity.Property(e => e.ShipToAddress).HasMaxLength(200);
            entity.Property(e => e.ShipToId).HasColumnName("ShipToID");
            entity.Property(e => e.ShipToName).HasMaxLength(200);
            entity.Property(e => e.Sodate)
                .HasColumnType("datetime")
                .HasColumnName("SODate");
            entity.Property(e => e.Sono)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SONo");
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TotalValue).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UoM)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewSalesTransactions>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewSalesTransactions");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Discounts1).HasColumnType("money");
            entity.Property(e => e.Discounts2).HasColumnType("money");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.Gross1).HasColumnType("money");
            entity.Property(e => e.Gross2).HasColumnType("money");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ItemAmount).HasColumnType("money");
            entity.Property(e => e.ItemCost).HasColumnType("money");
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LocationName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.NetAmount).HasColumnType("money");
            entity.Property(e => e.Qty).HasColumnType("money");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");
            entity.Property(e => e.TotalQty).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TransID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.VatAmount).HasColumnType("money");
        });

        modelBuilder.Entity<ViewSoldItemsSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewSoldItemsSummary");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Soldqty)
                .HasColumnType("money")
                .HasColumnName("SOLDQty");
        });

        modelBuilder.Entity<ViewSoldItemsSummaryByBatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewSoldItemsSummaryByBatch");

            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Soldqty)
                .HasColumnType("money")
                .HasColumnName("SOLDQty");
        });

        modelBuilder.Entity<ViewSoldItemsSummaryByLocation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewSoldItemsSummaryByLocation");

            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.InPcs).HasColumnType("money");
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Soldqty)
                .HasColumnType("money")
                .HasColumnName("SOLDQty");
        });

        modelBuilder.Entity<ViewStation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStation");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Bpdrpcs)
                .HasColumnType("money")
                .HasColumnName("BPDRPCS");
            entity.Property(e => e.Bpdrqty)
                .HasColumnType("money")
                .HasColumnName("BPDRQTY");
            entity.Property(e => e.Classification)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLASSIFICATION");
            entity.Property(e => e.Classtype)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("classtype");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.Emppcs)
                .HasColumnType("money")
                .HasColumnName("EMPPCS");
            entity.Property(e => e.Empqty)
                .HasColumnType("money")
                .HasColumnName("EMPQTY");
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Stationpcs)
                .HasColumnType("money")
                .HasColumnName("STATIONPCS");
            entity.Property(e => e.Stationqty)
                .HasColumnType("money")
                .HasColumnName("STATIONQTY");
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStationDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStationDetails");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Bpdrpcs)
                .HasColumnType("money")
                .HasColumnName("BPDRPCS");
            entity.Property(e => e.Bpdrqty)
                .HasColumnType("money")
                .HasColumnName("BPDRQTY");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Emppcs)
                .HasColumnType("money")
                .HasColumnName("EMPPCS");
            entity.Property(e => e.Empqty)
                .HasColumnType("money")
                .HasColumnName("EMPQTY");
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Stationpcs)
                .HasColumnType("money")
                .HasColumnName("STATIONPCS");
            entity.Property(e => e.Stationqty)
                .HasColumnType("money")
                .HasColumnName("STATIONQTY");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStationInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStationInventory");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BalQty).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.Balance)
                .HasColumnType("money")
                .HasColumnName("balance");
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Bpdrpcs)
                .HasColumnType("money")
                .HasColumnName("BPDRPCS");
            entity.Property(e => e.Bpdrqty)
                .HasColumnType("money")
                .HasColumnName("BPDRQTY");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Emppcs)
                .HasColumnType("money")
                .HasColumnName("EMPPCS");
            entity.Property(e => e.Empqty)
                .HasColumnType("money")
                .HasColumnName("EMPQTY");
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Stationpcs)
                .HasColumnType("money")
                .HasColumnName("STATIONPCS");
            entity.Property(e => e.Stationqty)
                .HasColumnType("money")
                .HasColumnName("STATIONQTY");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStoreDeliverySummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStoreDeliverySummary");

            entity.Property(e => e.CustomerId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.TotalQty).HasColumnType("money");
        });

        modelBuilder.Entity<ViewStoreDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStoreDetails");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Classification)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLASSIFICATION");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryNote)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Isvalidated).HasColumnName("ISVALIDATED");
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.LotNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.NewLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NewLocationId).HasColumnName("NewLocationID");
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.PackSize)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Poamount)
                .HasColumnType("money")
                .HasColumnName("POAmount");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODate");
            entity.Property(e => e.Pokey)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POKey");
            entity.Property(e => e.Poprice)
                .HasColumnType("money")
                .HasColumnName("POPrice");
            entity.Property(e => e.Poqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RECQty");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Storeid).HasColumnName("STOREID");
            entity.Property(e => e.Storename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("STORENAME");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.Thawpcs)
                .HasColumnType("money")
                .HasColumnName("THAWPCS");
            entity.Property(e => e.Thawqty)
                .HasColumnType("money")
                .HasColumnName("THAWQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Transid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TRANSID");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UnitAmount).HasColumnType("money");
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.UnitValue).HasColumnType("money");
            entity.Property(e => e.Validatedby)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("VALIDATEDBY");
            entity.Property(e => e.Validateddate)
                .HasColumnType("datetime")
                .HasColumnName("VALIDATEDDATE");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStoreInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStoreInventory");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStoreRunningInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStoreRunningInventory");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Begqty)
                .HasColumnType("money")
                .HasColumnName("BEGQTY");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ConsumePcs).HasColumnType("money");
            entity.Property(e => e.ConsumeQty).HasColumnType("money");
            entity.Property(e => e.IsDinning).HasColumnName("isDinning");
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Stadjpcs)
                .HasColumnType("money")
                .HasColumnName("STADJPCS");
            entity.Property(e => e.Stadjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("STADJQTY");
            entity.Property(e => e.StatioQty).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.StationPcs).HasColumnType("money");
            entity.Property(e => e.StationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.Stransinpcs)
                .HasColumnType("money")
                .HasColumnName("STRANSINPCS");
            entity.Property(e => e.Stransinqty)
                .HasColumnType("money")
                .HasColumnName("STRANSINQTY");
            entity.Property(e => e.Stransoutpcs)
                .HasColumnType("money")
                .HasColumnName("STRANSOUTPCS");
            entity.Property(e => e.Stransoutqty)
                .HasColumnType("money")
                .HasColumnName("STRANSOUTQTY");
            entity.Property(e => e.Totalpcs)
                .HasColumnType("money")
                .HasColumnName("TOTALPCS");
            entity.Property(e => e.Transinpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSINPCS");
            entity.Property(e => e.Transinqty)
                .HasColumnType("money")
                .HasColumnName("TRANSINQTY");
            entity.Property(e => e.Transoutpcs)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTPCS");
            entity.Property(e => e.Transoutqty)
                .HasColumnType("money")
                .HasColumnName("TRANSOUTQTY");
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStoreSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStoreSummary");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.Pokey)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POKey");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewStoreSummaryByPd>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewStoreSummaryByPD");

            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.ExpDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("OUTQty");
            entity.Property(e => e.Pokey)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("POKey");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("PRDQty");
            entity.Property(e => e.QtyWt).HasColumnType("money");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("numeric(38, 0)")
                .HasColumnName("RETQty");
            entity.Property(e => e.Storepcs)
                .HasColumnType("money")
                .HasColumnName("STOREPCS");
            entity.Property(e => e.Storeqty)
                .HasColumnType("money")
                .HasColumnName("STOREQTY");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Varpcs)
                .HasColumnType("money")
                .HasColumnName("VARPCS");
            entity.Property(e => e.Varqty)
                .HasColumnType("money")
                .HasColumnName("VARQTY");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewSysAccount>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewSysAccount");

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.Department)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Designation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EditBy)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.FullName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsAr).HasColumnName("IsAR");
            entity.Property(e => e.IsAranalysis).HasColumnName("IsARAnalysis");
            entity.Property(e => e.IsBom).HasColumnName("IsBOM");
            entity.Property(e => e.IsDrsummary).HasColumnName("IsDRSummary");
            entity.Property(e => e.IsExpenseByGl).HasColumnName("IsExpenseByGL");
            entity.Property(e => e.IsGlaccounts).HasColumnName("IsGLAccounts");
            entity.Property(e => e.IsSisummary).HasColumnName("IsSISummary");
            entity.Property(e => e.IsSoa).HasColumnName("IsSOA");
            entity.Property(e => e.IsStoreInventory)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.IsVatpurchases).HasColumnName("IsVATPurchases");
            entity.Property(e => e.IsVatsales).HasColumnName("IsVATSales");
            entity.Property(e => e.IsViewRfq).HasColumnName("IsViewRFQ");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestGroup)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.Storetype)
                .HasMaxLength(50)
                .HasColumnName("storetype");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ViewTempExpenseByGl>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewTempExpenseByGL");

            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GLAccount");
            entity.Property(e => e.GlgroupDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GLGroupDesc");
            entity.Property(e => e.GlgroupNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GLGroupNo");
            entity.Property(e => e.Glno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GLNo");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<ViewTempInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewTempInventory");

            entity.Property(e => e.Actualpcs)
                .HasColumnType("money")
                .HasColumnName("ACTUALPCS");
            entity.Property(e => e.Adjpcs)
                .HasColumnType("money")
                .HasColumnName("ADJPCS");
            entity.Property(e => e.Adjqty)
                .HasColumnType("money")
                .HasColumnName("ADJQTY");
            entity.Property(e => e.Balancepcs)
                .HasColumnType("money")
                .HasColumnName("BALANCEPCS");
            entity.Property(e => e.BaseUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Begpcs)
                .HasColumnType("money")
                .HasColumnName("BEGPCS");
            entity.Property(e => e.Bpdrpcs)
                .HasColumnType("money")
                .HasColumnName("BPDRPCS");
            entity.Property(e => e.Bpdrqty)
                .HasColumnType("money")
                .HasColumnName("BPDRQTY");
            entity.Property(e => e.Emppcs)
                .HasColumnType("money")
                .HasColumnName("EMPPCS");
            entity.Property(e => e.Empqty)
                .HasColumnType("money")
                .HasColumnName("EMPQTY");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Outpcs)
                .HasColumnType("money")
                .HasColumnName("OUTPCS");
            entity.Property(e => e.Outqty)
                .HasColumnType("money")
                .HasColumnName("OUTQTY");
            entity.Property(e => e.Prdpcs)
                .HasColumnType("money")
                .HasColumnName("PRDPCS");
            entity.Property(e => e.Prdqty)
                .HasColumnType("money")
                .HasColumnName("PRDQTY");
            entity.Property(e => e.Recpcs)
                .HasColumnType("money")
                .HasColumnName("RECPCS");
            entity.Property(e => e.Recqty)
                .HasColumnType("money")
                .HasColumnName("RECQTY");
            entity.Property(e => e.Rejpcs)
                .HasColumnType("money")
                .HasColumnName("REJPCS");
            entity.Property(e => e.Rejqty)
                .HasColumnType("money")
                .HasColumnName("REJQTY");
            entity.Property(e => e.Retpcs)
                .HasColumnType("money")
                .HasColumnName("RETPCS");
            entity.Property(e => e.Retqty)
                .HasColumnType("money")
                .HasColumnName("RETQTY");
            entity.Property(e => e.SalesUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Soldpcs)
                .HasColumnType("money")
                .HasColumnName("SOLDPCS");
            entity.Property(e => e.Soldqty)
                .HasColumnType("money")
                .HasColumnName("SOLDQTY");
            entity.Property(e => e.Unit1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Unit2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Variancepcs)
                .HasColumnType("money")
                .HasColumnName("VARIANCEPCS");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewTempOrderSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewTempOrderSummary");

            entity.Property(e => e.Branch1).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch10).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch11).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch12).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch2).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch3).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch4).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch5).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch6).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch7).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch8).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Branch9).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CurrentUser)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.Terminal)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ViewVoucher>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewVoucher");

            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvname)
                .HasMaxLength(50)
                .HasColumnName("CVName");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.VoucherId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VoucherID");
        });

        modelBuilder.Entity<ViewVoucherDetails>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewVoucherDetails");

            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvname)
                .HasMaxLength(50)
                .HasColumnName("CVName");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.DetailsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(50)
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glno)
                .HasMaxLength(50)
                .HasColumnName("GLNo");
            entity.Property(e => e.InvoiceDate).HasMaxLength(50);
            entity.Property(e => e.OfficeAddress).HasMaxLength(100);
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.VoucherId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VoucherID");
        });

        modelBuilder.Entity<ViewVoucherPaymentSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewVoucherPaymentSummary");

            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
        });

        modelBuilder.Entity<ViewVoucherPayments>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewVoucherPayments");

            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.CheckAmount).HasColumnType("money");
            entity.Property(e => e.CheckDate).HasColumnType("datetime");
            entity.Property(e => e.CheckNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvname)
                .HasMaxLength(50)
                .HasColumnName("CVName");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Interest).HasColumnType("money");
            entity.Property(e => e.PaymentId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PaymentID");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.VoucherId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VoucherID");
        });

        modelBuilder.Entity<ViewWasteItems>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewWasteItems");

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Expr1)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialGroupId).HasColumnName("MaterialGroupID");
            entity.Property(e => e.MaterialGroupName).HasMaxLength(50);
            entity.Property(e => e.MaterialName).HasMaxLength(100);
            entity.Property(e => e.MaterialType).HasMaxLength(50);
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Transid)
                .ValueGeneratedOnAdd()
                .HasColumnName("TRANSID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.Unitamount)
                .HasColumnType("money")
                .HasColumnName("unitamount");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        modelBuilder.Entity<ViewYtdsales>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewYTDSales");

            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustomerName).HasMaxLength(200);
            entity.Property(e => e.SalesPos)
                .HasColumnType("money")
                .HasColumnName("SalesPOS");
        });

        modelBuilder.Entity<Voucher>(entity =>
        {
            entity.HasKey(e => new { e.Clientid, e.Cvtype, e.Cvno });

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.CheckDate).HasMaxLength(50);
            entity.Property(e => e.CheckNo).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvname)
                .HasMaxLength(50)
                .HasColumnName("CVName");
            entity.Property(e => e.EditBy).HasMaxLength(100);
            entity.Property(e => e.EditDate).HasColumnType("datetime");
            entity.Property(e => e.IsApproved).HasDefaultValue((short)0);
            entity.Property(e => e.IsCancel).HasDefaultValue((short)0);
            entity.Property(e => e.IsLock).HasDefaultValue((short)0);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("money");
            entity.Property(e => e.VoucherId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VoucherID");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Voucher)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK_Voucher_Suppliers");
        });

        modelBuilder.Entity<VoucherDetails>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Debit).HasColumnType("money");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.DetailsId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DetailsID");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(50)
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glno)
                .HasMaxLength(50)
                .HasColumnName("GLNo");
            entity.Property(e => e.InvoiceDate).HasMaxLength(50);
            entity.Property(e => e.Pokey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("POKey");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.SupplierId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);

            entity.HasOne(d => d.Voucher).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Cvtype, d.Cvno })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VoucherDetails_Voucher1");
        });

        modelBuilder.Entity<VoucherPayments>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.Balance).HasColumnType("money");
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.CheckAmount).HasColumnType("money");
            entity.Property(e => e.CheckDate).HasColumnType("datetime");
            entity.Property(e => e.CheckNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.Credit).HasColumnType("money");
            entity.Property(e => e.Cvdate)
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.Cvno)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CVNo");
            entity.Property(e => e.Cvtype).HasColumnName("CVType");
            entity.Property(e => e.Interest).HasColumnType("money");
            entity.Property(e => e.IsPosted).HasDefaultValue((short)0);
            entity.Property(e => e.OpenBalance).HasColumnType("money");
            entity.Property(e => e.PaymentId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PaymentID");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(100);

            entity.HasOne(d => d.Voucher).WithMany()
                .HasForeignKey(d => new { d.Clientid, d.Cvtype, d.Cvno })
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VoucherPayments_Voucher");
        });

        modelBuilder.Entity<WasteItem>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Clientid).HasColumnName("CLIENTID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PreparedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.TransNo).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Transid)
                .ValueGeneratedOnAdd()
                .HasColumnName("TRANSID");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.UnitCost).HasColumnType("money");
            entity.Property(e => e.Unitamount)
                .HasColumnType("money")
                .HasColumnName("unitamount");
            entity.Property(e => e.Wastepcs)
                .HasColumnType("money")
                .HasColumnName("WASTEPCS");
            entity.Property(e => e.Wasteqty)
                .HasColumnType("money")
                .HasColumnName("WASTEQTY");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
