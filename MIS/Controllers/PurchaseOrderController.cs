using System;
using System.Collections.Generic;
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

            int pageSize = length > 0 ? length :10;
            int offSet = start >= 0 ? start : 0;
            string ? search = string.IsNullOrWhiteSpace(searchValue) ? null : searchValue.Trim();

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
        

    }
}