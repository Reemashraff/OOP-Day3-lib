using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Day3_lib
{
    internal class EBook: Book
    {
        public double FileSize;

        public void ShowEBook()
        {
            ShowInfo();
            Console.WriteLine("File Size: " + FileSize );
        }
    }
}
