using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MIS.Models;
using Serilog;

namespace MIS.Controllers
{
    [Route("[controller]")]
    public class PurchaseOrderController : Controller
    {
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly Func<SqlConnection> _connectionFactory;
        public PurchaseOrderController(ILogger<PurchaseOrderController> logger, Func<SqlConnection> connectionFactory)
        {
            _logger = logger;
            _connectionFactory = connectionFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }

        [HttpGet("GetPurchaseOrders")]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] int draw, [FromQuery] int start, [FromQuery] int length, [FromQuery(Name = "search[value]")] string? searchValue = null)
        {

            int pageSize = length > 0 ? length : 10;
            int offSet = start >= 0 ? start : 0;
            string? search = string.IsNullOrWhiteSpace(searchValue) ? null : searchValue.Trim();

            const string sql = """"
                    Select Count(1) From dbo.PurchaseOrder WITH(NOLOCK);
                    Select Count(1) From dbo.PurchaseOrder WITH(NOLOCK)
                    Where @Search IS NULL
                    OR Pono LIKE '%' + @Search + '%'
                    OR SupplierName LIKE '%' + @Search + '%'
                    Select
                    PurchaseId,
                    Pono,
                    PODate,
                    POkey,
                    Remarks,
                    SupplierId,
                    SupplierName,
                    SupplierAddress,
                    DeliveryDate,
                    TotalDue,
                    IsComplete
                    From dbo.PurchaseOrder With(NOLOCK)
                    Where @Search IS NULL
                    Or Pono LIKE '%' + @Search + '%'
                    Or SupplierName LIKE '%' + @Search + '%'
                    Or Pokey Like '%' + @Search + '%'
                    Order By PODate DESC
                    OFFSET @Offset ROWS
                    Fetch NEXT @PageSize ROWS ONLY;
            """";

            try
            {
                await using var conn = _connectionFactory();
                await conn.OpenAsync();

                using var multi = await conn.QueryMultipleAsync(sql, new
                {
                    Search = search,
                    Offset = offSet,
                    PageSize = pageSize
                });

                int recordsTotal = await multi.ReadFirstAsync<int>();
                int recordsFiltered = await multi.ReadFirstAsync<int>();
                var purchaseOrders = (await multi.ReadAsync<PurchaseOrder>()).ToList();

                var jsonData = new
                {
                    draw,
                    recordsTotal,
                    recordsFiltered,
                    data = purchaseOrders
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error loading purchase orders for DataTables with search {Search}, start {Start}, length {Length}", search, offSet, pageSize);
                TempData["Error"] = "Unable to load data";
                return View(new List<PurchaseOrder>());
            }

        }

        [HttpPost("CreatePurchaseOrder")]

        public async Task<IActionResult> CreatePurchaseOrder([FromBody] PurchaseOrder purchaseOrder, CancellationToken cancellationToken = default)
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            if (purchaseOrder == null)
            {
                return BadRequest("Purchase order data is required.");
            }
            const string sql = @"
                INSERT INTO dbo.PurchaseOrder (Clientid, Potype, Podate, Poyr, Pono, SupplierId, SupplierName, 
                SupplierAddress, AttentionTo, DeliverTo, DeliveryDate, CreditTerms, QuoteYr, QuoteNo, Rsno, Rsdate, TotalDue, 
                Remarks, Terms, Delivery, IsComplete, RequestBy, ApprovedBy, CreatedDate, CreatedBy, EditDate, EditBy, Pokey,
                Reference, VATInclusive, VATExAmount, NetDue, ConfirmBy, ConfirmDate, ROYR, RONo)

                VALUES (@Clientid, @Potype, @Podate, @Poyr, @Pono, @SupplierId, @SupplierName, @SupplierAddress, 
                @AttentionTo, @DeliverTo, @DeliveryDate, @CreditTerms, @QuoteYr, @QuoteNo, @Rsno, @Rsdate, @TotalDue, @Remarks, 
                @Terms, @Delivery, @IsComplete, @RequestBy, @ApprovedBy, GETDATE(), @CreatedBy, NULL, NULL, @Pokey, @Reference, @VATInclusive, @VATExAmount,
                 @NetDue, @ConfirmBy, @ConfirmDate, @ROYR, @RONo);

                SELECT CAST(SCOPE_IDENTITY() as bigint);
            ";

            await using var conn = _connectionFactory();
            await conn.OpenAsync(cancellationToken);
            await using var transaction = await conn.BeginTransactionAsync(cancellationToken);

            try
            {
                var parameters =
                    new
                    {
                        purchaseOrder.Clientid,
                        purchaseOrder.Potype,
                        purchaseOrder.Podate,
                        purchaseOrder.Poyr,
                        purchaseOrder.Pono,
                        purchaseOrder.SupplierId,
                        purchaseOrder.SupplierName,
                        purchaseOrder.SupplierAddress,
                        purchaseOrder.AttentionTo,
                        purchaseOrder.DeliverTo,
                        purchaseOrder.DeliveryDate,
                        purchaseOrder.CreditTerms,
                        purchaseOrder.QuoteYr,
                        purchaseOrder.QuoteNo,
                        purchaseOrder.Rsno,
                        purchaseOrder.Rsdate,
                        purchaseOrder.TotalDue,
                        purchaseOrder.Remarks,
                        purchaseOrder.Terms,
                        purchaseOrder.Delivery,
                        purchaseOrder.IsComplete,
                        purchaseOrder.RequestBy,
                        purchaseOrder.ApprovedBy,
                        CreatedBy = User.Identity?.Name ?? "System",
                        purchaseOrder.Pokey,
                        purchaseOrder.Reference,
                        purchaseOrder.Vatinclusive,
                        purchaseOrder.VatexAmount,
                        purchaseOrder.NetDue,
                        purchaseOrder.ConfirmBy,
                        purchaseOrder.ConfirmDate,
                        purchaseOrder.Royr,
                        purchaseOrder.Rono
                    };
                    var command = new CommandDefinition(
                        sql, parameters, transaction: transaction, cancellationToken: cancellationToken);
                    var newPurchaseId = await conn.ExecuteScalarAsync<long>(command);
                    
                 await transaction.CommitAsync(cancellationToken);
                 return CreatedAtAction(nameof(GetPurchaseOrders), new { id = newPurchaseId }, new { PurchaseId = newPurchaseId });
                //var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
                //var newPurchaseId = await conn.ExecuteScalarAsync<long>(command);
            }
            catch(OperationCanceledException)
            {
                await RollbackSafelyAsync(transaction);
                Log.Warning("Operation was canceled while creating a new purchase order.");
                throw;
            }
            catch (Exception ex)
            {
                await RollbackSafelyAsync(transaction);
                Log.Error(ex, "Error creating a new purchase order");
                return StatusCode(500, "An error occurred while creating the purchase order.");
            }
           
        }
        private async Task RollbackSafelyAsync(DbTransaction transaction)
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error rolling back the transaction");
                }
        }

        [HttpGet("GeneratePoNumber")]
        public async Task<IActionResult> GeneratePoNumber()
        {
            const string sql = """
                                SELECT TOP (1) Pono
                                FROM dbo.PurchaseOrder WITH (NOLOCK)
                                ORDER BY PODate DESC, PurchaseId DESC;
                                """;
            string ? latestPo = await _connectionFactory().QueryFirstOrDefaultAsync<string>(sql);

            int nextPoNumber = int.TryParse(latestPo?.Trim(), out int lastSequence) && lastSequence > 0 ? lastSequence + 1 : 1001;

            DateTime poDate = DateTime.Now;
            string year = (poDate.Year % 100).ToString("00");
            string poNo = nextPoNumber.ToString();
            string poKey = $"{year}-{nextPoNumber:D5}";

            return Ok(new
            {
                PoNo = poNo,
                PoKey = poKey
            });
        }

    }
}
