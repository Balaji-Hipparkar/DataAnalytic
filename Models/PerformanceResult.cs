namespace DATA_Performsnce.Models
{
    /// <summary>
    /// Stores benchmark test result for comparing data access techniques.
    /// Returned as JSON to the UI for display in the results table and chart.
    /// </summary>
    public class PerformanceResult
    {
        // Name of the technique (e.g., "ADO.NET Raw", "Dapper", "Entity Framework")
        public string Technique { get; set; }

        // CRUD operation tested (e.g., "READ", "INSERT", "UPDATE", "DELETE")
        public string Operation { get; set; }

        // Number of records processed in this benchmark run
        public int RecordCount { get; set; }

        // Execution time measured by Stopwatch (in milliseconds)
        public long TimeTakenMs { get; set; }

        // "Success" or error message if the technique failed
        public string Status { get; set; }
    }
}
