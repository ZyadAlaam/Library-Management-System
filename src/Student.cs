using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    class Student
    {
        public string name { get; set; }
        public string email { get; set; }
        public string department { get; set; }
        public int id { get; set; }
        public int semester { get; set; }
        public double phone { get; set; }

        public Student(string N, string E, string D, int I, int S, double P)
        {

            name = N;
            email = E;
            department = D;
            semester = S;
            id = I;
            phone = P;
        }
        public override string ToString()
        {
            return "Name : " + name +  "\nID : " + id +  "\nE-Mail : " + email + "\nDepartment : " + department + "\nSemester : " + semester + "\nPhone : " + phone ;
        }
    }
}
