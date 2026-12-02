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
        public async Task<IActionResult> Index()
        {
            const string sql = """
                    Select Top(20)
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
                From dbo.Suppliers
                Order by SupplierName;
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
