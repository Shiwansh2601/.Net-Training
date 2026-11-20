using System;
using Day22_Design_Patterns;

namespace Day22DesignPatterns
{
	internal class Program
	{
		public static void Main()
    {
       INotification notificationFactory=NotificationFactory.Create("SMS");

       notificationFactory.Send();
    }
	}
}
