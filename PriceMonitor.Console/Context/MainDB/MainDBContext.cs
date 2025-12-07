using PriceMonitor.Console.Context.MainDB.Domain;
using System;
using System.Configuration;
using System.Data.Entity;

namespace PriceMonitor.Console.Context.MainDB
{
    public class MainDBContext : DbContext
    {
        public MainDBContext()
            : base(ConfigurationManager.ConnectionStrings["MainDBConnectionString"].ConnectionString)
        {
            Database.SetInitializer<MainDBContext>(null);

            this.Database.CommandTimeout = 120;

            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;

            this.Database.Log = s => System.Diagnostics.Debug.WriteLine(s);
        }

        public DbSet<ScrapeConfig> ScrapeConfig { get; set; }
        public DbSet<UserNotifications> UserNotifications { get; set; }
    }
}
