using PriceMonitor.Console.Context.Kabum.Domain;
using System;
using System.Configuration;
using System.Data.Entity;

namespace PriceMonitor.Console.Context.Kabum
{
    public class KabumContext : DbContext
    {
        public KabumContext()
            : base(ConfigurationManager.ConnectionStrings["KabumDBConnectionString"].ConnectionString)
        {
            Database.SetInitializer<KabumContext>(null);

            this.Database.CommandTimeout = 120;

            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;

            this.Database.Log = s => System.Diagnostics.Debug.WriteLine(s);
        }

        public DbSet<ItensPriceHistory> ItensPriceHistories { get; set; }
    }
}
