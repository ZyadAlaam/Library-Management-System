using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    class BooksReturned : BooksIssued
    {
        public BooksReturned(string N, string E, string D, int I, int S, double P, double iS, int q, int bo, string book, string a)
            : base(N, E, D, I, S, P, I, q, bo, book, a)
        {
        }
        public override void TotalBooks()
        {
            Quantity = Quantity + 1;
        }
        public override string ToString()
        {
            return base.ToString();
        }
    }
}

