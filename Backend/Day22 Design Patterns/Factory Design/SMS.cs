using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Day22_Design_Patterns
{
  public class SMS : INotification
  {
    public void Send()
    {
      Console.WriteLine("Notification from SMS");
    }
  }
}