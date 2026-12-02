using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DATA_Performsnce.Models.DataAccess
{
    /// <summary>
    /// ============================================================
    /// TECHNIQUE 5: Stored Procedure + ADO.NET
    /// ============================================================
    /// Industry Use: Banks, healthcare, fintech, insurance, government
    /// Speed Rank:   VERY FAST (pre-compiled execution plans in SQL Server)
    /// 
    /// HOW IT WORKS:
    /// - SQL logic lives inside SQL Server as stored procedures (SPs)
    /// - App calls SP by name using CommandType.StoredProcedure
    /// - SQL Server caches and reuses the execution plan (no re-compilation)
    /// 
    /// PROS: Pre-compiled plans, security (no raw SQL exposed), centralized logic
    /// CONS: Business logic split between app and DB, harder to version control
    /// 
    /// PREREQUISITE: Run Scripts/StoredProcedures.sql in SSMS before using this!
    /// ============================================================
    /// </summary>
    public class StoredProcRepository
    {
        private readonly string _connectionString;

        public StoredProcRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["TestDBConnection"].ConnectionString;
        }

        /// <summary>
        /// READ ALL - Calls sp_GetAllEmployees or sp_GetTopNEmployees.
        /// CommandType.StoredProcedure tells ADO.NET to call an SP, not raw SQL.
        /// </summary>
        public List<Employe> GetAll(int? topN = null)
        {
            var employees = new List<Employe>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string spName = topN.HasValue ? "sp_GetTopNEmployees" : "sp_GetAllEmployees";

                using (var cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (topN.HasValue)
                        cmd.Parameters.AddWithValue("@TopN", topN.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            return employees;
        }

        /// <summary>
        /// READ BY ID - Calls sp_GetEmployeeById stored procedure.
        /// </summary>
        public Employe GetById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_GetEmployeeById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpId", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapFromReader(reader);
                        return null;
                    }
                }
            }
        }

        /// <summary>
        /// INSERT - Calls sp_InsertEmployee, returns new EmpId from SCOPE_IDENTITY().
        /// </summary>
        public int Insert(Employe emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_InsertEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddEmployeeParams(cmd, emp);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// UPDATE - Calls sp_UpdateEmployee with all employee fields.
        /// </summary>
        public bool Update(Employe emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_UpdateEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpId", emp.EmpId);
                    AddEmployeeParams(cmd, emp);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// DELETE - Calls sp_DeleteEmployee with EmpId parameter.
        /// </summary>
        public bool Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_DeleteEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpId", id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ========================================
        // HELPER: Map SqlDataReader row -> Employe object
        // ========================================
        private Employe MapFromReader(SqlDataReader reader)
        {
            int idxEmpId = reader.GetOrdinal("EmpId");
            int idxEmpName = reader.GetOrdinal("EmpName");
            int idxEmail = reader.GetOrdinal("Email");
            int idxPhone = reader.GetOrdinal("Phone");
            int idxGender = reader.GetOrdinal("Gender");
            int idxAge = reader.GetOrdinal("Age");
            int idxDepartment = reader.GetOrdinal("Department");
            int idxDesignation = reader.GetOrdinal("Designation");
            int idxSalary = reader.GetOrdinal("Salary");
            int idxJoiningDate = reader.GetOrdinal("JoiningDate");

            return new Employe
            {
                EmpId = Convert.ToInt32(reader.GetValue(idxEmpId)),
                EmpName = reader.IsDBNull(idxEmpName) ? null : reader.GetValue(idxEmpName).ToString(),
                Email = reader.IsDBNull(idxEmail) ? null : reader.GetValue(idxEmail).ToString(),
                Phone = reader.IsDBNull(idxPhone) ? null : reader.GetValue(idxPhone).ToString(),
                Gender = reader.IsDBNull(idxGender) ? null : reader.GetValue(idxGender).ToString(),
                Age = reader.IsDBNull(idxAge) ? (int?)null : Convert.ToInt32(reader.GetValue(idxAge)),
                Department = reader.IsDBNull(idxDepartment) ? null : reader.GetValue(idxDepartment).ToString(),
                Designation = reader.IsDBNull(idxDesignation) ? null : reader.GetValue(idxDesignation).ToString(),
                Salary = reader.IsDBNull(idxSalary) ? (decimal?)null : Convert.ToDecimal(reader.GetValue(idxSalary)),
                JoiningDate = reader.IsDBNull(idxJoiningDate) ? (DateTime?)null : Convert.ToDateTime(reader.GetValue(idxJoiningDate))
            };
        }

        // ========================================
        // HELPER: Add employee parameters to SqlCommand
        // ========================================
        private void AddEmployeeParams(SqlCommand cmd, Employe emp)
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
