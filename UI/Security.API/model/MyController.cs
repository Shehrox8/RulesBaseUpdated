using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace Security.API.model
{
    public class MyController : ControllerBase
    {
        protected readonly IConfiguration Configuration;
        public MyController(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        //public override OkObjectResult Ok([ActionResultObjectValue] object value)
        // {

        //var clincKeyval = Configuration["clinicInfo:clincKey"];

        //var result = new
        //{
        //    status = "success",
        //    clincKey = clincKeyval,
        //    message = "data fetched",
        //    data = value
        //};


        //return base.Ok(result);
        //}
    }

}
