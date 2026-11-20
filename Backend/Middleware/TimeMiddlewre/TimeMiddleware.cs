using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Middleware.TimeMiddlewre
{
    public class TimeMiddleware
    {  

        RequestDelegate requestDelegate;
        public TimeMiddleware(RequestDelegate requestDelegate)
        {
            this.requestDelegate=requestDelegate;  //DI
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            var Dt1=DateTime.Now;
            await Task.Delay(5000);
            Console.WriteLine(Dt1.Date);

             var Dt2=DateTime.Now;
             
            Console.WriteLine(Dt2.Date);
            await requestDelegate(httpContext);  // It will search new middleware otherwise controller


        }
    }
}