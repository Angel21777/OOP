using System;

namespace Person
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student[] listPerson = new Student[]
            {
                new Student(),new Student("Ivan",1234567891,987654321,"kst",1,12345678)
            };
            for (int i = 0; i < listPerson.Length; i++)
            {
                
                listPerson[i].InputStudent();
                Console.WriteLine("----------------------------");
            }
            Console.WriteLine("");
            for (int i = 0; i < listPerson.Length; i++)
            {
                listPerson[i].OutputStudent();
                Console.WriteLine("----------------------------");
            }
        }
    }
}
