using Csla;
using Csla.Configuration;
using Csla.Rules.CommonRules;

using Academic.Library.Configuration;
using Academic.Library.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Academic.DalEfCore.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BOTest
{
    public class ContainerFixture
    {
        public ContainerFixture()
        {
            var serviceCollection = new ServiceCollection();
            //  serviceCollection
            //    .AddHttpContextAccessor()
            //    .AddHttpClient();
              serviceCollection.AddTransient<UserEdit>();
            //  serviceCollection.AddScoped<IDataPortal>();
            serviceCollection.AddCsla();
            serviceCollection.AddDalEfCore();
            ServiceProvider = serviceCollection.BuildServiceProvider();
        }

        public ServiceProvider ServiceProvider { get; private set; }
    }
}
