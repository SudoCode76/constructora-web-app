using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using constructora.Models;

namespace constructora.Controllers
{
    [Authorize]
    public class AdministratorController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        public class ChartViewModel
        {
            public List<string> Labels { get; set; }
            public List<object> Datasets { get; set; }
        }

        // GET: Administrator
        public ActionResult Index()
        {
            // Obtener ventas agrupadas por mes
            var monthlySales = db.tbsales
                .GroupBy(s => new { Year = s.saleDate.Year, Month = s.saleDate.Month })
                .Select(group => new
                {
                    Year = group.Key.Year,
                    Month = group.Key.Month,
                    TotalSales = group.Sum(s => s.totalSale)
                })
                .OrderBy(g => g.Year)
                .ThenBy(g => g.Month)
                .ToList();

            // Convertir a un formato que Chart.js pueda entender
            var chartData = new ChartViewModel
            {
                Labels = monthlySales.Select(s => $"{s.Month}-{s.Year}").ToList(),
                Datasets = new List<object>
                {
                    new
                    {
                        label = "Ventas por Mes",
                        data = monthlySales.Select(s => s.TotalSales),
                        backgroundColor = "rgba(75, 192, 192, 0.2)",
                        borderColor = "rgba(75, 192, 192, 1)",
                        borderWidth = 1
                    }
                }
            };

            // Pasar los datos a la vista
            return View(chartData);
        }
    }
}
