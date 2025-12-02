using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2Core.Models
{
    internal class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        public decimal Budget { get; set; }

        public DateTime DateOfCreation { get; set; }


        public int Serial { get; set; }


        public int DeptManagerId { get; set; }


        //Navigation Property

        public List<Employee>? Employees { get; set; }








    }
}
