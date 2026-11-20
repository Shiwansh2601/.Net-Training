using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DummyProject.Models
{
    public class Employee
    {
        public int EId { get; set; }
        public string EName { get; set; }=null!;
        public string EDesignation { get; set; }=null!;

        public int DId{get ;set;}    // Foreign Key

        public Department department{get ; set;}  // One to one (Navigation)
    }
}