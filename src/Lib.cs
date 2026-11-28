using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    class Librarians : Employee
    {
        public float salary { get; set; }

        public Librarians(string N, int I, int P, float W) : base(N, I, P, W)
        {
        }
        public override void GetSalary()
        {
            salary = (float)(50 * workhours);
        }
        public override string ToString()
        {
            return base.ToString() + "\nSalary : " + salary ;

        }

    }
}
