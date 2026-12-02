using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DATA_Performsnce.Models.DataAccess
{
    /// <summary>
    /// ============================================================
    /// TECHNIQUE 4: Entity Framework 6 (LINQ to Entities)
    /// ============================================================
    /// Industry Use: Most .NET enterprise applications, startups, SaaS products
    /// Speed Rank:   🐌 SLOWEST (heavy ORM overhead, change tracking, proxy generation)
    /// 
    /// HOW IT WORKS:
    /// - DbContext manages database connection and entity tracking
    /// - LINQ queries (like .Where(), .Select(), .OrderBy()) are translated to SQL
    /// - EF tracks all changes to entities and generates SQL on SaveChanges()
    /// - Supports lazy loading, eager loading, and explicit loading
    /// 
    /// PROS: Minimal SQL needed, LINQ queries, automatic change tracking, migrations
    /// CONS: Slowest for bulk reads, high memory usage, complex generated SQL
    /// 
    /// TIP: AsNoTracking() disables change tracking for read-only queries,
    ///      significantly improving read performance (we use it in GetAll).
    /// ============================================================
    /// </summary>
    public class EntityFrameworkRepository
    {
        /// <summary>
        /// READ ALL - LINQ query translated to SQL by EF's query provider.
        /// AsNoTracking() tells EF "I won't modify these objects" — skips
        /// the overhead of creating change tracking proxies (30-50% faster reads).
        /// </summary>
        public List<Employe> GetAll(int? topN = null)
        {
            using (var context = new TestDBContext())
            {
                // AsNoTracking = read-only mode = faster reads
                IQueryable<Employe> query = context.Employes.AsNoTracking();

                if (topN.HasValue)
                {
                    // LINQ .Take(N) becomes SQL "SELECT TOP N"
                    query = query.Take(topN.Value);
                }

                // .ToList() executes the SQL and materializes all rows into objects
                return query.ToList();
            }
        }

        /// <summary>
        /// READ BY ID - EF's Find() uses primary key for lookup.
        /// Find() first checks the local cache (DbContext), then hits DB if not found.
        /// </summary>
        public Employe GetById(int id)
        {
            using (var context = new TestDBContext())
            {
                // Find() searches by primary key — fastest single-record lookup in EF
                return context.Employes.Find(id);
            }
        }

        /// <summary>
        /// INSERT - Add() marks entity as "Added", SaveChanges() generates INSERT SQL.
        /// After SaveChanges(), EF automatically populates emp.EmpId with the new identity.
        /// </summary>
        public int Insert(Employe emp)
        {
            using (var context = new TestDBContext())
            {
                context.Employes.Add(emp);         // Mark as "Added" in change tracker
                context.SaveChanges();              // Generates & executes INSERT SQL
                return emp.EmpId;                   // EF auto-fills the identity value
            }
        }

        /// <summary>
        /// UPDATE - Attach entity and mark as Modified.
        /// EF generates UPDATE SQL for ALL columns (not just changed ones).
        /// </summary>
        public bool Update(Employe emp)
        {
            using (var context = new TestDBContext())
            {
                // Attach the disconnected entity and mark entire entity as modified
                context.Entry(emp).State = EntityState.Modified;
                return context.SaveChanges() > 0;   // Returns number of rows affected
            }
        }

        /// <summary>
        /// DELETE - Find the entity first, then Remove() it.
        /// EF requires the entity to be tracked before deletion.
        /// </summary>
        public bool Delete(int id)
        {
            using (var context = new TestDBContext())
            {
                var emp = context.Employes.Find(id);
                if (emp == null) return false;

                context.Employes.Remove(emp);        // Mark as "Deleted"
                return context.SaveChanges() > 0;    // Generates DELETE SQL
            }
        }
    }
}
