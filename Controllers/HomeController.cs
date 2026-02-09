using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using ReportProject.Models;
using System.Diagnostics;
using System.Reflection;

namespace ReportProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;


        public HomeController(ILogger<HomeController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public async Task<IActionResult> Generate()
        {
            LocalReport rpt1 = await GetLocalReport("Report.ReportTicket");

            var reportData = new List<Reports>
        {
            new Reports { Name = "John Doe", Age = 30 },
            new Reports { Name = "Jane Smith", Age = 25 }
        };

            ReportDataSource rds = new ReportDataSource("ReportDataSet", reportData);
            rpt1.DataSources.Add(rds);
            rpt1.Refresh();

            byte[] pdfBytes = rpt1.Render("PDF");
            return File(pdfBytes, "application/pdf", "Report.pdf");
        }

        //private async Task<LocalReport> GetLocalReport(string reportName)
        //{
        //    // wwwroot/Reports folder থেকে
        //    string reportPath = Path.Combine(
        //        _webHostEnvironment.WebRootPath,
        //        "Reports",
        //        $"{reportName}.rdlc"
        //    );

        //    if (!System.IO.File.Exists(reportPath))
        //        throw new FileNotFoundException($"Report not found: {reportPath}");

        //    LocalReport report = new LocalReport
        //    {
        //        DisplayName = reportName,
        //        ReportPath = reportPath
        //    };

        //    report.DataSources.Clear();

        //    return await Task.FromResult(report);
        //}

        //public async Task<IActionResult> Generate()
        //{
        //    LocalReport rpt1 = GetLocalReportFromWwwroot("Reports/TextReport.rdlc");

        //    var reportData = new List<Reports>
        //{
        //    new Reports { Name = "John Doe", Age = 30 },
        //    new Reports { Name = "Jane Smith", Age = 25 }
        //};

        //    ReportDataSource rds = new ReportDataSource("ReportDataSet", reportData);
        //    rpt1.DataSources.Add(rds);
        //    rpt1.Refresh();

        //    byte[] pdfBytes = rpt1.Render("PDF");
        //    return File(pdfBytes, "application/pdf", "Report.pdf");
        //}

        //private LocalReport GetLocalReportFromWwwroot(string relativePath)
        //{
        //    string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

        //    if (!System.IO.File.Exists(fullPath))
        //        throw new FileNotFoundException($"Report not found: {fullPath}");

        //    LocalReport report = new LocalReport();
        //    report.ReportPath = fullPath;

        //    return report;
        //}

        public static async Task<LocalReport> GetLocalReport(string rptName)
        {
            string assemblyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebReport.dll");
            Assembly assembly = Assembly.LoadFrom(assemblyPath);
            string[] resourceNames = assembly.GetManifestResourceNames();
            string resourceNameToLoad = "WebReport." + rptName + ".rdlc";
            Stream resourceStream = assembly.GetManifestResourceStream(resourceNameToLoad)
                                    ?? throw new Exception("Resource " + resourceNameToLoad + " not found in assembly");

            LocalReport Rpt1a = new LocalReport
            {
                DisplayName = rptName
            };

            Rpt1a.LoadReportDefinition(resourceStream);
            Rpt1a.DataSources.Clear();

            return await Task.FromResult(Rpt1a);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
