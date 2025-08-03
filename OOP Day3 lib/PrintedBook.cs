using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Day3_lib
{
    internal class PrintedBook : Book
    {
        public int PageCount;

        public void ShowPrintedBook()
        {
            ShowInfo();
            Console.WriteLine("Page Count: " + PageCount );
        }
    }
}
