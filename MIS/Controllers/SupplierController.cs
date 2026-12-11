using Dapper;
using Microsoft.AspNetCore.Mvc;
using MIS.Models;
using Serilog;
using System.Data.SqlClient;

namespace MIS.Controllers
{
    public class SupplierController : Controller
    {
        private readonly Func<SqlConnection> _connectionFactory;

        public SupplierController(Func<SqlConnection> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        //Get Suppliers
        [HttpGet]
        public IActionResult Index()
        {
            return View(); 
        }

        public async Task<IActionResult> GetSuppliers([FromQuery] int draw, [FromQuery] int start, [FromQuery] int length, [FromQuery(Name ="search[value]")] string? searchValue = null)
        {
            int pageSize = length > 0 ? length : 10;
            int offSet = start >= 0 ? start : 0;
            string? search = string.IsNullOrWhiteSpace(searchValue) ? null : searchValue.Trim();

            const string sql = """
                Select Count(1) From dbo.Suppliers WITH(NOLOCK);

                Select Count(1) From dbo.Suppliers WITH(NOLOCK)
                Where @Search IS NULL
                OR SupplierName LIKE '%' + @Search + '%'
                OR SupplierTIN LIKE '%' + @Search + '%'
                Or ContactPerson LIKE '%' + @Search + '%'

                Select
                    SupplierId,
                    SupplierName,
                    TradeName,
                    OfficeAddress,
                    SupplierTin,
                    OfficeTelNo,
                    MobileNo,
                    OfficeFaxNo,
                    ContactPerson,
                    CreditTerms
                From dbo.Suppliers With(NOLOCK)
                Where @Search IS NULL
                OR SupplierName LIKE '%' + @Search + '%'
                OR SupplierTIN LIKE '%' + @Search + '%'
                Or ContactPerson LIKE '%' + @Search + '%'
                Order By SupplierName
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            """;

            try
            {
                await using var conn = _connectionFactory();
                await conn.OpenAsync();

                using var multi = await conn.QueryMultipleAsync(sql, new
                {
                    Search = search,
                    Offset = offSet,
                    PageSize = pageSize,
                });

                int recordsTotal = await multi.ReadFirstAsync<int>();
                int recordsFiltered = await multi.ReadFirstAsync<int>();

                var data = (await multi.ReadAsync<Suppliers>()).ToList();

                var jsonData = new
                {
                    draw,
                    recordsTotal,
                    recordsFiltered,
                    data
                };
                return Ok(jsonData);

                //return Json(new
                //{
                //    draw,
                //    recordsTotal,
                //    recordsFiltered,
                //    data
                //});

                //var suppliers = (await conn.QueryAsync<Suppliers>(sql)).ToList();
                //return View(suppliers);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error loading suppliers for DataTables with search {Search}, start {Start}, length {Length}", search, offSet, pageSize);
                TempData["Error"] = "Unable to load data";
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Unable to load suppliers." });
            }
        }

        
    }
}
