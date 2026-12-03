using Dapper;
using Microsoft.AspNetCore.Mvc;
using MIS.Models;
using Serilog;
using System.Data.SqlClient;
using System.Threading.Tasks;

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
        public async Task<IActionResult> Index([FromQuery] int draw, [FromQuery] int start, [FromQuery] int length, [FromQuery(Name = "search[value]")] string? searchValue = null)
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
                    SupplierTIN,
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

                var suppliers = (await conn.QueryAsync<Suppliers>(sql)).ToList();
                return View(suppliers);
            }
            catch (Exception ex)           
            {
                Log.Error(ex, "Error loading suppliers");
                TempData["Error"] = "Unable to load data";
                return View(new List<Suppliers>());

            }   
        }
    }
}
