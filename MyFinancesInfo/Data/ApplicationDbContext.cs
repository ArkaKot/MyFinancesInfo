using Microsoft.EntityFrameworkCore;
using MyFinancesInfo.Models.Configurations;
using MyFinancesInfo.Models.Domains;
using MyFinancesInfo.Properties;
using System;
using System.Collections.Generic;

using System.Text;
using System.Windows;

namespace MyFinancesInfo.Data
{
    public class ApplicationDbContext : DbContext
    {
        private static string _connectionString = $@"Server={Settings.Default.ServerAddres}\{Settings.Default.ServerName};
        Database={Settings.Default.BaseName};User Id={Settings.Default.UserBaseName};Password={Settings.Default.UserBasePassword};TrustServerCertificate=True;";

        

    //    public ApplicationDbContext(
    //DbContextOptions<ApplicationDbContext> options)
    //: base(options)
    //    {
    //    }
        public ApplicationDbContext() : base(ConnectionString())
        {
           
        }
        private static DbContextOptions<ApplicationDbContext> ConnectionString()
        {
            var connectionOptions = new DbContextOptionsBuilder<ApplicationDbContext>();

            connectionOptions.UseSqlServer(_connectionString);

            return connectionOptions.Options;
        }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        }
    }
}
