using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using DATA_Performsnce.Models;
using DATA_Performsnce.Models.DataAccess;

namespace DATA_Performsnce.Controllers
{
    /// <summary>
    /// Main controller for the Data Access Performance Benchmark Dashboard.
    /// Uses System.Diagnostics.Stopwatch for precise timing of each technique.
    /// </summary>
    public class HomeController : Controller
    {
        // ============================================================
        // PAGE: Main Benchmark Dashboard
        // ============================================================
        public ActionResult Index()
        {
            return View();
        }

        // ============================================================
        // AJAX ENDPOINT: Run ALL 5 benchmarks at once for comparison
        // Called when user clicks "🚀 Run All 5 Benchmarks"
        // Returns JSON array sorted by time (fastest first)
        // ============================================================
        [HttpPost]
        public JsonResult RunAllBenchmarks(string operation, int recordCount)
        {
            // All 5 industry-standard techniques to benchmark
            var techniques = new[]
            {
                "ADO.NET Raw",        // Technique 1: SqlDataReader
                "ADO.NET DataTable",  // Technique 2: SqlDataAdapter + DataTable
                "Dapper",             // Technique 3: Micro-ORM
                "Entity Framework",   // Technique 4: Full ORM with LINQ
                "Stored Procedure"    // Technique 5: Pre-compiled SP
            };

            var results = new List<PerformanceResult>();

            foreach (var tech in techniques)
            {
                results.Add(ExecuteBenchmark(tech, operation, recordCount));
            }

            // Sort results by execution time — fastest technique first
            return Json(results.OrderBy(r => r.TimeTakenMs).ToList());
        }

        // ============================================================
        // AJAX ENDPOINT: Run a SINGLE benchmark test
        // Called when user clicks an individual technique button
        // ============================================================
        [HttpPost]
        public JsonResult RunBenchmark(string technique, string operation, int recordCount)
        {
            var result = ExecuteBenchmark(technique, operation, recordCount);
            return Json(result);
        }

        // ============================================================
        // CORE ENGINE: Execute benchmark for a given technique + operation
        // Uses Stopwatch for high-precision timing (accurate to microseconds)
        // ============================================================
        private PerformanceResult ExecuteBenchmark(string technique, string operation, int recordCount)
        {
            var sw = new Stopwatch();
            var result = new PerformanceResult
            {
                Technique = technique,
                Operation = operation,
                RecordCount = 0
            };

            try
            {
                switch (technique)
                {
                    case "ADO.NET Raw":
                        ExecuteAdoNetRaw(operation, recordCount, sw, result);
                        break;
                    case "ADO.NET DataTable":
                        ExecuteAdoNetDataTable(operation, recordCount, sw, result);
                        break;
                    case "Dapper":
                        ExecuteDapper(operation, recordCount, sw, result);
                        break;
                    case "Entity Framework":
                        ExecuteEntityFramework(operation, recordCount, sw, result);
                        break;
                    case "Stored Procedure":
                        ExecuteStoredProcedure(operation, recordCount, sw, result);
                        break;
                }
                result.Status = "Success";
            }
            catch (Exception ex)
            {
                result.Status = "Error: " + ex.Message;
                result.TimeTakenMs = sw.ElapsedMilliseconds;
            }

            return result;
        }

        // ============================================================
        // TECHNIQUE 1: ADO.NET Raw (SqlDataReader)
        // Uses manual reader.GetXXX() for each column
        // ============================================================
        private void ExecuteAdoNetRaw(string operation, int recordCount, Stopwatch sw, PerformanceResult result)
        {
            var repo = new AdoNetRawRepository();

            switch (operation)
            {
                case "READ":
                    sw.Start();
                    var data = repo.GetAll(recordCount > 0 ? recordCount : (int?)null);
                    sw.Stop();
                    result.RecordCount = data.Count;
                    break;

                case "READ_BY_ID":
                    sw.Start();
                    var emp = repo.GetById(1);
                    sw.Stop();
                    result.RecordCount = emp != null ? 1 : 0;
                    break;

                case "INSERT":
                    var newEmp = CreateTestEmployee();
                    sw.Start();
                    int newId = repo.Insert(newEmp);
                    sw.Stop();
                    result.RecordCount = 1;
                    repo.Delete(newId); // Cleanup test data
                    break;

                case "UPDATE":
                    var existing = repo.GetById(1);
                    if (existing != null)
                    {
                        existing.Salary = (existing.Salary ?? 0) + 1;
                        sw.Start();
                        repo.Update(existing);
                        sw.Stop();
                        result.RecordCount = 1;
                    }
                    break;

                case "DELETE":
                    var tempEmp = CreateTestEmployee();
                    int tempId = repo.Insert(tempEmp); // Create temp record
                    sw.Start();
                    repo.Delete(tempId);               // Then time the delete
                    sw.Stop();
                    result.RecordCount = 1;
                    break;
            }

            result.TimeTakenMs = sw.ElapsedMilliseconds;
        }

        // ============================================================
        // TECHNIQUE 2: ADO.NET DataTable (SqlDataAdapter)
        // Loads entire result into memory via Fill()
        // ============================================================
        private void ExecuteAdoNetDataTable(string operation, int recordCount, Stopwatch sw, PerformanceResult result)
        {
            var repo = new AdoNetDataTableRepository();

            switch (operation)
            {
                case "READ":
                    sw.Start();
                    var data = repo.GetAll(recordCount > 0 ? recordCount : (int?)null);
                    sw.Stop();
                    result.RecordCount = data.Count;
                    break;

                case "READ_BY_ID":
                    sw.Start();
                    var emp = repo.GetById(1);
                    sw.Stop();
                    result.RecordCount = emp != null ? 1 : 0;
                    break;

                case "INSERT":
                    var newEmp = CreateTestEmployee();
                    sw.Start();
                    int newId = repo.Insert(newEmp);
                    sw.Stop();
                    result.RecordCount = 1;
                    repo.Delete(newId);
                    break;

                case "UPDATE":
                    var existing = repo.GetById(1);
                    if (existing != null)
                    {
                        existing.Salary = (existing.Salary ?? 0) + 1;
                        sw.Start();
                        repo.Update(existing);
                        sw.Stop();
                        result.RecordCount = 1;
                    }
                    break;

                case "DELETE":
                    var tempEmp = CreateTestEmployee();
                    int tempId = repo.Insert(tempEmp);
                    sw.Start();
                    repo.Delete(tempId);
                    sw.Stop();
                    result.RecordCount = 1;
                    break;
            }

            result.TimeTakenMs = sw.ElapsedMilliseconds;
        }

        // ============================================================
        // TECHNIQUE 3: Dapper (Micro-ORM)
        // conn.Query<T>() auto-maps columns to properties
        // ============================================================
        private void ExecuteDapper(string operation, int recordCount, Stopwatch sw, PerformanceResult result)
        {
            var repo = new DapperRepository();

            switch (operation)
            {
                case "READ":
                    sw.Start();
                    var data = repo.GetAll(recordCount > 0 ? recordCount : (int?)null);
                    sw.Stop();
                    result.RecordCount = data.Count;
                    break;

                case "READ_BY_ID":
                    sw.Start();
                    var emp = repo.GetById(1);
                    sw.Stop();
                    result.RecordCount = emp != null ? 1 : 0;
                    break;

                case "INSERT":
                    var newEmp = CreateTestEmployee();
                    sw.Start();
                    int newId = repo.Insert(newEmp);
                    sw.Stop();
                    result.RecordCount = 1;
                    repo.Delete(newId);
                    break;

                case "UPDATE":
                    var existing = repo.GetById(1);
                    if (existing != null)
                    {
                        existing.Salary = (existing.Salary ?? 0) + 1;
                        sw.Start();
                        repo.Update(existing);
                        sw.Stop();
                        result.RecordCount = 1;
                    }
                    break;

                case "DELETE":
                    var tempEmp = CreateTestEmployee();
                    int tempId = repo.Insert(tempEmp);
                    sw.Start();
                    repo.Delete(tempId);
                    sw.Stop();
                    result.RecordCount = 1;
                    break;
            }

            result.TimeTakenMs = sw.ElapsedMilliseconds;
        }

        // ============================================================
        // TECHNIQUE 4: Entity Framework 6 (LINQ)
        // Uses DbContext + LINQ queries translated to SQL
        // ============================================================
        private void ExecuteEntityFramework(string operation, int recordCount, Stopwatch sw, PerformanceResult result)
        {
            var repo = new EntityFrameworkRepository();

            switch (operation)
            {
                case "READ":
                    sw.Start();
                    var data = repo.GetAll(recordCount > 0 ? recordCount : (int?)null);
                    sw.Stop();
                    result.RecordCount = data.Count;
                    break;

                case "READ_BY_ID":
                    sw.Start();
                    var emp = repo.GetById(1);
                    sw.Stop();
                    result.RecordCount = emp != null ? 1 : 0;
                    break;

                case "INSERT":
                    var newEmp = CreateTestEmployee();
                    sw.Start();
                    int newId = repo.Insert(newEmp);
                    sw.Stop();
                    result.RecordCount = 1;
                    repo.Delete(newId);
                    break;

                case "UPDATE":
                    var existing = repo.GetById(1);
                    if (existing != null)
                    {
                        existing.Salary = (existing.Salary ?? 0) + 1;
                        sw.Start();
                        repo.Update(existing);
                        sw.Stop();
                        result.RecordCount = 1;
                    }
                    break;

                case "DELETE":
                    var tempEmp = CreateTestEmployee();
                    int tempId = repo.Insert(tempEmp);
                    sw.Start();
                    repo.Delete(tempId);
                    sw.Stop();
                    result.RecordCount = 1;
                    break;
            }

            result.TimeTakenMs = sw.ElapsedMilliseconds;
        }

        // ============================================================
        // TECHNIQUE 5: Stored Procedure + ADO.NET
        // Calls pre-compiled SPs in SQL Server
        // ============================================================
        private void ExecuteStoredProcedure(string operation, int recordCount, Stopwatch sw, PerformanceResult result)
        {
            var repo = new StoredProcRepository();

            switch (operation)
            {
                case "READ":
                    sw.Start();
                    var data = repo.GetAll(recordCount > 0 ? recordCount : (int?)null);
                    sw.Stop();
                    result.RecordCount = data.Count;
                    break;

                case "READ_BY_ID":
                    sw.Start();
                    var emp = repo.GetById(1);
                    sw.Stop();
                    result.RecordCount = emp != null ? 1 : 0;
                    break;

                case "INSERT":
                    var newEmp = CreateTestEmployee();
                    sw.Start();
                    int newId = repo.Insert(newEmp);
                    sw.Stop();
                    result.RecordCount = 1;
                    repo.Delete(newId);
                    break;

                case "UPDATE":
                    var existing = repo.GetById(1);
                    if (existing != null)
                    {
                        existing.Salary = (existing.Salary ?? 0) + 1;
                        sw.Start();
                        repo.Update(existing);
                        sw.Stop();
                        result.RecordCount = 1;
                    }
                    break;

                case "DELETE":
                    var tempEmp = CreateTestEmployee();
                    int tempId = repo.Insert(tempEmp);
                    sw.Start();
                    repo.Delete(tempId);
                    sw.Stop();
                    result.RecordCount = 1;
                    break;
            }

            result.TimeTakenMs = sw.ElapsedMilliseconds;
        }

        // ============================================================
        // HELPER: Create a test employee for INSERT/DELETE benchmarks
        // Uses unique name to avoid conflicts with real data
        // ============================================================
        private Employe CreateTestEmployee()
        {
            string uniqueSuffix = Guid.NewGuid().ToString("N").Substring(0, 8);
            return new Employe
            {
                EmpName = "BENCHMARK_TEST_" + uniqueSuffix,
                Email = "benchmark_" + uniqueSuffix + "@gmail.com",
                Phone = "9999999999",
                Gender = "Male",
                Age = 28,
                Department = "IT",
                Designation = "Software Developer",
                Salary = 50000,
                JoiningDate = DateTime.Now
            };
        }

        // ============================================================
        // DEFAULT PAGES (kept from original project)
        // ============================================================
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}