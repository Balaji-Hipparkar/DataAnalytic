using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace DATA_Performsnce.Models.DataAccess
{
    /// <summary>
    /// ============================================================
    /// TECHNIQUE 1: ADO.NET Raw (SqlDataReader)
    /// ============================================================
    /// Industry Use: Banks, legacy enterprise, high-frequency trading
    /// Speed Rank:   FASTEST (direct wire-level access)
    /// 
    /// HOW IT WORKS:
    /// - Opens a SqlConnection to SQL Server
    /// - Executes SQL via SqlCommand
    /// - Reads results row-by-row using SqlDataReader (forward-only, read-only stream)
    /// - Manually maps each column to object properties
    /// 
    /// PROS: Fastest possible speed, minimal memory, full control
    /// CONS: Lots of boilerplate code, manual mapping, error-prone
    /// ============================================================
    /// </summary>
    public class AdoNetRawRepository
    {
        private readonly string _connectionString;

        private const string SelectColumns =
            "EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate";

        public AdoNetRawRepository()
        {
            // Read connection string from Web.config
            _connectionString = ConfigurationManager.ConnectionStrings["TestDBConnection"].ConnectionString;
        }

        /// <summary>
        /// READ ALL - Uses SqlDataReader for fastest forward-only streaming.
        /// SqlDataReader reads one row at a time without loading entire dataset into memory.
        /// </summary>
        public List<Employe> GetAll(int? topN = null)
        {
            var employees = new List<Employe>();

            // Build query - TOP N limits rows for benchmarking different record counts
            string query = topN.HasValue
                ? string.Format("SELECT TOP {0} {1} FROM Employe", topN.Value, SelectColumns)
                : string.Format("SELECT {0} FROM Employe", SelectColumns);

            // 'using' ensures connection is closed even if an exception occurs
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader()) // Forward-only, read-only cursor
                {
                    while (reader.Read()) // Read one row at a time
                    {
                        employees.Add(MapFromReader(reader));
                    }
                }
            }
            return employees;
        }

        /// <summary>
        /// READ BY ID - Parameterized query prevents SQL injection.
        /// Uses @EmpId parameter instead of string concatenation.
        /// </summary>
        public Employe GetById(int id)
        {
            Employe emp = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    string.Format("SELECT {0} FROM Employe WHERE EmpId = @EmpId", SelectColumns), conn))
                {
                    cmd.Parameters.AddWithValue("@EmpId", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            emp = MapFromReader(reader);
                        }
                    }
                }
            }
            return emp;
        }

        /// <summary>
        /// INSERT - Inserts a new employee and returns the auto-generated EmpId.
        /// SCOPE_IDENTITY() returns the last identity value in the current scope.
        /// </summary>
        public int Insert(Employe emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    @"INSERT INTO Employe (EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate) 
                      VALUES (@EmpName, @Email, @Phone, @Gender, @Age, @Department, @Designation, @Salary, @JoiningDate); 
                      SELECT SCOPE_IDENTITY();", conn))
                {
                    AddEmployeeParams(cmd, emp);

                    // ExecuteScalar returns the first column of the first row (the new ID)
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// UPDATE - Updates all fields for an existing employee.
        /// ExecuteNonQuery returns the number of rows affected.
        /// </summary>
        public bool Update(Employe emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    @"UPDATE Employe 
                      SET EmpName=@EmpName, Email=@Email, Phone=@Phone, Gender=@Gender, Age=@Age,
                          Department=@Department, Designation=@Designation, Salary=@Salary, JoiningDate=@JoiningDate
                      WHERE EmpId=@EmpId", conn))
                {
                    cmd.Parameters.AddWithValue("@EmpId", emp.EmpId);
                    AddEmployeeParams(cmd, emp);

                    return cmd.ExecuteNonQuery() > 0; // true if at least 1 row updated
                }
            }
        }

        /// <summary>
        /// DELETE - Removes an employee by EmpId.
        /// Always use parameterized queries to prevent SQL injection.
        /// </summary>
        public bool Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Employe WHERE EmpId=@EmpId", conn))
                {
                    cmd.Parameters.AddWithValue("@EmpId", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Manual column index mapping from SqlDataReader to Employe.
        /// </summary>
        private static Employe MapFromReader(SqlDataReader reader)
        {
            return new Employe
            {
                EmpId = Convert.ToInt32(reader.GetValue(0)),
                EmpName = reader.IsDBNull(1) ? null : reader.GetValue(1).ToString(),
                Email = reader.IsDBNull(2) ? null : reader.GetValue(2).ToString(),
                Phone = reader.IsDBNull(3) ? null : reader.GetValue(3).ToString(),
                Gender = reader.IsDBNull(4) ? null : reader.GetValue(4).ToString(),
                Age = reader.IsDBNull(5) ? (int?)null : Convert.ToInt32(reader.GetValue(5)),
                Department = reader.IsDBNull(6) ? null : reader.GetValue(6).ToString(),
                Designation = reader.IsDBNull(7) ? null : reader.GetValue(7).ToString(),
                Salary = reader.IsDBNull(8) ? (decimal?)null : Convert.ToDecimal(reader.GetValue(8)),
                JoiningDate = reader.IsDBNull(9) ? (DateTime?)null : Convert.ToDateTime(reader.GetValue(9))
            };
        }

        /// <summary>
        /// Adds shared INSERT/UPDATE parameters to SqlCommand.
        /// </summary>
        private static void AddEmployeeParams(SqlCommand cmd, Employe emp)
        {
            cmd.Parameters.AddWithValue("@EmpName", (object)emp.EmpName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object)emp.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object)emp.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Gender", (object)emp.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", (object)emp.Age ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Department", (object)emp.Department ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Designation", (object)emp.Designation ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Salary", (object)emp.Salary ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@JoiningDate", (object)emp.JoiningDate ?? DBNull.Value);
        }
    }
}
