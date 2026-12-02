using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DATA_Performsnce.Models.DataAccess
{
    /// <summary>
    /// ============================================================
    /// TECHNIQUE 2: ADO.NET DataTable (SqlDataAdapter)
    /// ============================================================
    /// Industry Use: Enterprise reporting, batch processing, data exports
    /// Speed Rank:   MEDIUM (loads entire result into memory first)
    /// 
    /// HOW IT WORKS:
    /// - SqlDataAdapter acts as a bridge between DataTable and SQL Server
    /// - Fill() method loads ALL rows into an in-memory DataTable (disconnected)
    /// - Data can be filtered/sorted in memory without hitting DB again
    /// - Works in "disconnected" mode -- DB connection closes after Fill()
    /// 
    /// PROS: Good for batch operations, in-memory filtering, disconnected model
    /// CONS: Higher memory usage (loads all data at once), slower than DataReader
    /// ============================================================
    /// </summary>
    public class AdoNetDataTableRepository
    {
        private readonly string _connectionString;

        private const string SelectColumns =
            "EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate";

        public AdoNetDataTableRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["TestDBConnection"].ConnectionString;
        }

        /// <summary>
        /// READ ALL - SqlDataAdapter.Fill() loads entire result set into DataTable.
        /// Unlike DataReader, DataTable holds ALL rows in memory simultaneously.
        /// </summary>
        public List<Employe> GetAll(int? topN = null)
        {
            var employees = new List<Employe>();
            string query = topN.HasValue
                ? string.Format("SELECT TOP {0} {1} FROM Employe", topN.Value, SelectColumns)
                : string.Format("SELECT {0} FROM Employe", SelectColumns);

            using (var conn = new SqlConnection(_connectionString))
            {
                // SqlDataAdapter manages connection open/close automatically
                var adapter = new SqlDataAdapter(query, conn);
                var dt = new DataTable();

                adapter.Fill(dt); // Loads ALL matching rows into memory at once

                // Convert DataRows to Employe objects
                foreach (DataRow row in dt.Rows)
                {
                    employees.Add(MapFromRow(row));
                }
            }
            return employees;
        }

        /// <summary>
        /// READ BY ID - Uses parameterized query with DataAdapter.
        /// Loads single row into DataTable.
        /// </summary>
        public Employe GetById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var adapter = new SqlDataAdapter(
                    string.Format("SELECT {0} FROM Employe WHERE EmpId = @EmpId", SelectColumns), conn);
                adapter.SelectCommand.Parameters.AddWithValue("@EmpId", id);

                var dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0) return null;

                return MapFromRow(dt.Rows[0]);
            }
        }

        /// <summary>
        /// INSERT - Uses SqlCommand directly and returns the auto-generated EmpId via SCOPE_IDENTITY().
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
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// UPDATE - Updates employee record using parameterized SqlCommand.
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

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// DELETE - Removes employee by EmpId.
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
        /// Maps a DataRow to an Employe model object.
        /// </summary>
        private static Employe MapFromRow(DataRow row)
        {
            return new Employe
            {
                EmpId = Convert.ToInt32(row["EmpId"]),
                EmpName = row["EmpName"] == DBNull.Value ? null : row["EmpName"].ToString(),
                Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString(),
                Phone = row["Phone"] == DBNull.Value ? null : row["Phone"].ToString(),
                Gender = row["Gender"] == DBNull.Value ? null : row["Gender"].ToString(),
                Age = row["Age"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["Age"]),
                Department = row["Department"] == DBNull.Value ? null : row["Department"].ToString(),
                Designation = row["Designation"] == DBNull.Value ? null : row["Designation"].ToString(),
                Salary = row["Salary"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(row["Salary"]),
                JoiningDate = row["JoiningDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["JoiningDate"])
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
