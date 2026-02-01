using System;
using System.Collections.Generic;
using System.Linq;

namespace Task15._6._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var classes = new[]
            {
                new Classroom { Students = {"Evgeniy", "Sergey", "Andrew"}, },
                new Classroom { Students = {"Anna", "Viktor", "Vladimir"}, },
                new Classroom { Students = {"Bulat", "Alex", "Galina"}, }
            };
            var allStudents = GetAllStudents(classes);

            Console.WriteLine(string.Join(" ", allStudents));
        }
        static string[] GetAllStudents(Classroom[] classes)
        {
            string[] result = classes.SelectMany(t1 => t1.Students).ToArray();
            return result;
        }

        public class Classroom
        {
            public List<string> Students = new List<string>();
        }
    }
}
