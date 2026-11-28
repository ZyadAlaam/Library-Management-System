using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    class Volunteer : Student
    {
        public float workhours { get; set; }
        public float discount { get; set; }
        public Volunteer(string N, string E, string D, int I, int S, double P, float W) : base(N, E, D, I, S, P)
        {
            workhours = W;
        }
        public float GetDiscount()
        {
            discount = (float)(0.05 * workhours);
            return discount;
        }
        public override string ToString()
        {
            return base.ToString()+"\nWork Hours: "+workhours+"\nDiscount: "+GetDiscount()+"%";
        }

    }
}
