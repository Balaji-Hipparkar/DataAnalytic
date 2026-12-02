using System.Data.Entity;

namespace DATA_Performsnce.Models
{
    /// <summary>
    /// Entity Framework 6 DbContext for TestDB database.
    /// Used ONLY by Technique 4 (Entity Framework LINQ) for benchmarking.
    /// 
    /// HOW IT WORKS:
    /// - DbContext manages the database connection and entity lifecycle
    /// - DbSet&lt;Employe&gt; represents the Employe table in code
    /// - LINQ queries on Employes are translated to SQL automatically
    /// - SaveChanges() persists all tracked changes (INSERT/UPDATE/DELETE)
    /// 
    /// Database.SetInitializer(null) = Don't auto-create or migrate the DB,
    /// because we're connecting to an EXISTING database with existing data.
    /// </summary>
    public class TestDBContext : DbContext
    {
        // Constructor: "name=TestDBConnection" references the connection string in Web.config
        public TestDBContext() : base("name=TestDBConnection")
        {
            // IMPORTANT: Disable Code First auto-migration and DB creation
            // We're using an existing DB with 50,000+ records — don't want EF modifying it
            Database.SetInitializer<TestDBContext>(null);
        }

        // DbSet maps to the Employe table - enables LINQ queries like:
        // context.Employes.Where(e => e.Department == "IT").ToList()
        public DbSet<Employe> Employes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Explicitly map to the exact table name in the database
            modelBuilder.Entity<Employe>().ToTable("Employe");
            base.OnModelCreating(modelBuilder);
        }
    }
}
