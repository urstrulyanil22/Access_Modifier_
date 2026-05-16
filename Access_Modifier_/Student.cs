using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Access_Modifier_
{
    internal class Student
    {

        internal int id;
        internal string name;
        internal int age;
        internal void Display()
        {
            Console.WriteLine("id is" + id);
            Console.WriteLine("Name is" + name);
            Console.WriteLine("Age is" + age);
        }
    }

}
