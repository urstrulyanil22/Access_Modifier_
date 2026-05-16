using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Access_Modifier_
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Class1 obj = new Class1();
            Console.WriteLine("Student id is " + obj.Id);
            Console.WriteLine("Student Name Is " + obj.name);
            Console.WriteLine("Student age Is" + obj.age);
            obj.Display();
            
            Student student = new Student();
            student.Display();

        }
    }
}
