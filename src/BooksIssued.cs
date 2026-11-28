using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBRARYFinalll
{
    class BooksIssued : Books
    {
        public BooksIssued(string N, string E, string D, int I, int S, double P, double iS, int q, int bo, string book, string a)
           : base(N, E, D, I, S, P, iS, q, bo, book, a)
        {
        }
        public virtual void TotalBooks()
        {
            Quantity = Quantity - 1;
        }
        public override string ToString()
        {
            return "Name : " + name + "\nID : " + id + "\nPhone : " + phone + "\nBook Name : " + BookName + "\nQuantity : " + Quantity + "\n Borrow days :" + BorrowDays;
        }
    
    }
}
