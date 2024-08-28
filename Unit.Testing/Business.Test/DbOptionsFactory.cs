using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Csla;
using Academic.Library.Security;
using Microsoft.Extensions.Hosting;
using Academic.DalEfCore.Configuration;

namespace BOTest
{

    public class DataPoratal1
    {
        private static IDataPortal<UserEdit> _dataPortalEdit;
       public  DataPoratal1(IDataPortal<UserEdit> dataPortalEdit)
        {
            _dataPortalEdit = dataPortalEdit;
        }
    }

    public class DbOptionsFactory
    {
        static DbOptionsFactory()
        {

           

            var builder = new ConfigurationBuilder()
              //  .AddJsonFile("appsettings.json")
                .Build();
           var connectionString = builder["Data:ConnectionStrings:PostgresDbString"];
            
      //      DbContextOptions = new DbContextOptionsBuilder<AcademicDBContext>()
         //   .UseNpgsql(connectionString)
         //       .Options;


          //  var connectionString = builder.GetConnectionString("PostgresDbString") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            DbContextOptions = new DbContextOptionsBuilder<AcademicDBContext>()
           .UseNpgsql(connectionString)
                .Options;


        }

        public static DbContextOptions<AcademicDBContext> DbContextOptions { get; }
    }
}
