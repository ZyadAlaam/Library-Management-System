using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    abstract class Employee
    {
        public string name { get; set; }
        public int id { get; set; }
        public int phone { get; set; }
        public float workhours;

        public float WorkHours
        {
            get
            {
                return workhours;
            }
            set
            {
                if (value > 0)
                    workhours = value;
            }
        }
        public Employee(string N, int I, int P, float W)
        {
            name = N;
            id = I;
            phone = P;
            WorkHours = W;
        }
        public abstract void GetSalary();
        public override string ToString()
        {
            return "Name : " + name + "\nID : " + id + "\nPhone : " + phone + "\nWorkHours : " + workhours;

        }
    }
}
