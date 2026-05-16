using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Class1
    {

        public int Id = 1;
        public String name = "ABC";
        public int age = 20;
        public void Display()
        {
            Console.WriteLine( $" id is {Id} Name is {name } age is {age}");
        }
    }
}
