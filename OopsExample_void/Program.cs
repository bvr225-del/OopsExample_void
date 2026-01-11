using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample_void
{
    internal class Program
    {
        static void Main(string[] args)
        {
            my_class obj = new my_class();
            obj.Add(10, 20);
            obj.display();
        }
    }
}
