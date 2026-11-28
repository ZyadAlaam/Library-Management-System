using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    class Books : Student
    {
        public double ISBN { get; set; }
        public int Quantity { get; set; }
        public int BorrowDays { get; set; }
        public string BookName { get; set; }
        public string Author { get; set; }
       
        public Books(string N, string E, string D, int I, int S, double P, double iS, int q, int bo, string book, string a)
        : base(N, E, D, I, S, P)
        {
            ISBN = iS;
            Quantity = q;
            BorrowDays = bo;
            BookName = book;
            Author = a;
        }
       
        public override string ToString()
        {
            return "BookName : " + BookName + "\nISBN : " + ISBN + "\nAuthor : " + Author ;
        }

    }
}
