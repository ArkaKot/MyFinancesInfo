//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;
//using System;
//using System.Linq;
//using System.Xml.Linq;

//namespace MyFinancesInfo.Data
//{
//    public class ApplicationDbContextFactory
//        : IDesignTimeDbContextFactory<ApplicationDbContext>
//    {
//        public ApplicationDbContext CreateDbContext(string[] args)
//        {
//            var configPath =
//                @"C:\Users\Arek\AppData\Local\MyFinancesInfo\MyFinancesInfo_Url_015aggklls0n1xwmm54rwiiiovccacno\1.0.0.0\user.config";

//            var document = XDocument.Load(configPath);

//            string GetSetting(string name)
//            {
//                return document
//                    .Descendants("setting")
//                    .FirstOrDefault(x => (string)x.Attribute("name") == name)?
//                    .Element("value")?.Value;
//            }

//            var server = GetSetting("ServerAddres");
//            var instance = GetSetting("ServerName");
//            var database = GetSetting("BaseName");
//            var user = GetSetting("UserBaseName");
//            var password = GetSetting("UserBasePassword");

//            if (string.IsNullOrWhiteSpace(server) ||
//                string.IsNullOrWhiteSpace(instance) ||
//                string.IsNullOrWhiteSpace(database))
//            {
//                throw new InvalidOperationException(
//                    "Nie udało się odczytać ustawień z user.config.");
//            }

//            var connectionString =
//                $"Server={server}\\{instance};Database={database};" +
//                $"User Id={user};Password={password};" +
//                "TrustServerCertificate=True;";

//            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
//                .UseSqlServer(connectionString)
//                .Options;

//            return new ApplicationDbContext(options);
//        }
//    }
//}