using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Singleton_Design
{
    public class PrinterService
    {
        static PrinterService printerService;

        private PrinterService()
        {
            
        }

        public static PrinterService request()
        {
            if(printerService==null)
            {
                printerService=new PrinterService();

            }

            return printerService;
        }

    }

    public class RnD1
    {
        public static void Main()
        {
            PrinterService obj1=PrinterService.request();

            PrinterService obj2=PrinterService.request();

            Console.WriteLine(obj1.GetHashCode());
            Console.WriteLine(obj2.GetHashCode());


            
        }
    }

    
}