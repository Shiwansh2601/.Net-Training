using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EmployeeMVC.Controllers
{
   
    public class EmployeeController : Controller
    {
        [HttpGet]
        public ActionResult MyPage()//MyPage will be view name 
        {
            ViewBag.CN = "UIT";
            //Passing data to the View
            ViewBag.Name = "Session";
            return View(); //Now this function/Action can give output to view 
        }

         public ActionResult MyLoginPage()//MyPage will be view name 
        {
            return View(); //Now this function/Action can give output to view 
        }
        
    }
}