using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Day22_Design_Patterns
{
    public class NotificationFactory
    {
        public static INotification Create(string type)
        {
             if (type == "SMS")
            return new SMS();

        if (type== "Email")
            return new Email();

        throw new ArgumentException("Invalid role");
        }
    }
}