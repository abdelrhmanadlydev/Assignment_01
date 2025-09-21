using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    using System;

    // Write C# program that Assigning one reference type variable to another
    // and modifying the object through one variable and mention what will happen


    class Program
    {
        class Person
        {
            public string Name;
        }

        static void Main()
        {
            // Create first object
            Person person1 = new Person();
            person1.Name = "Abdelrhman";

            // Assign person1 to person2 (both point to the same object in memory)
            Person person2 = person1;

            Console.WriteLine("Before modification:");
            Console.WriteLine("person1.Name = " + person1.Name);
            Console.WriteLine("person2.Name = " + person2.Name);

            // Modify the object through person2
            person2.Name = "Omar";

            Console.WriteLine("\nAfter modification:");
            Console.WriteLine("person1.Name = " + person1.Name);
            Console.WriteLine("person2.Name = " + person2.Name);
        }
    }

}
