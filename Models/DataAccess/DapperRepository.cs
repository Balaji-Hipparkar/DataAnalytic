using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using Dapper; // NuGet: Install-Package Dapper | Provides extension methods on IDbConnection

namespace DATA_Performsnce.Models.DataAccess
{
    /// <summary>
    /// ============================================================
    /// TECHNIQUE 3: Dapper (Micro-ORM)
    /// ============================================================
    /// Industry Use: Stack Overflow, high-performance web apps, microservices
    /// Speed Rank:   VERY FAST (nearly as fast as raw ADO.NET)
    /// 
    /// HOW IT WORKS:
    /// - Dapper extends IDbConnection with methods like Query&lt;T&gt;(), Execute()
    /// - Automatically maps SQL result columns to C# object properties BY NAME
    /// - No manual reader.GetString(0) mapping needed -- Dapper does it for you
    /// - Still uses raw SQL queries (not LINQ), giving you full SQL control
    /// 
    /// PROS: Near ADO.NET speed, automatic mapping, minimal boilerplate
    /// CONS: No change tracking, no lazy loading, requires SQL knowledge
    /// ============================================================
    /// </summary>
    public class DapperRepository
    {
        private readonly string _connectionString;

        private const string SelectColumns =
            "EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate";

        public DapperRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["TestDBConnection"].ConnectionString;
        }

        /// <summary>
        /// READ ALL - Dapper's Query&lt;T&gt;() auto-maps SQL columns to properties.
        /// Column names must match property names (case-insensitive).
        /// </summary>
        public List<Employe> GetAll(int? topN = null)
        {
            string query = topN.HasValue
                ? string.Format("SELECT TOP {0} {1} FROM Employe", topN.Value, SelectColumns)
                : string.Format("SELECT {0} FROM Employe", SelectColumns);

            using (var conn = new SqlConnection(_connectionString))
            {
                // .Query<T>() executes SQL and maps each row to Employe automatically
                return conn.Query<Employe>(query).ToList();
            }
        }

        /// <summary>
        /// READ BY ID - Uses anonymous object for parameterized query.
        /// new { EmpId = id } creates parameter @EmpId automatically.
        /// </summary>
        public Employe GetById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                return conn.QueryFirstOrDefault<Employe>(
                    string.Format("SELECT {0} FROM Employe WHERE EmpId = @EmpId", SelectColumns),
                    new { EmpId = id });
            }
        }

        /// <summary>
        /// INSERT - QuerySingle&lt;int&gt;() returns the SCOPE_IDENTITY() value.
        /// Parameters are automatically mapped from the Employe object.
        /// </summary>
        public int Insert(Employe emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                return conn.QuerySingle<int>(
                    @"INSERT INTO Employe (EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate) 
                      VALUES (@EmpName, @Email, @Phone, @Gender, @Age, @Department, @Designation, @Salary, @JoiningDate);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    emp);
            }
        }

        /// <summary>
        /// UPDATE - Execute() returns number of rows affected.
        /// </summary>
        public bool Update(Employe emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                int rows = conn.Execute(
                    @"UPDATE Employe 
                      SET EmpName=@EmpName, Email=@Email, Phone=@Phone, Gender=@Gender, Age=@Age,
                          Department=@Department, Designation=@Designation, Salary=@Salary, JoiningDate=@JoiningDate
                      WHERE EmpId=@EmpId",
                    emp);
                return rows > 0;
            }
        }

        /// <summary>
        /// DELETE - Simple parameterized delete via Execute().
        /// </summary>
        public bool Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                int rows = conn.Execute(
                    "DELETE FROM Employe WHERE EmpId=@EmpId",
                    new { EmpId = id });
                return rows > 0;
            }
        }
    }
}
