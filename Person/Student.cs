using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Person
{
    internal class Student : Person
    {
        protected string major;
        protected int group;
        protected int fNumber;
        public Student():base()
        {

        }
        public Student (string name, int egn, int idCard,string major, int group, int fNumber):base(name, egn, idCard)
        {
            this.major = major;
            this.group = group;
            this.fNumber = fNumber;
        }
        public string Major
        {
            get { return major; }
            set { major = value; }
        }
        public int Group
        { 
            get { return group; }
            set { group = value; }
        }
        public int FNumber
        { 
            get { return fNumber; }
            set { fNumber = value; }
        }
        public void InputStudent()
        {
            base.Input();
            Console.Write("Major: ");
            major = Console.ReadLine();
            Console.Write("Group: ");
            group = int.Parse(Console.ReadLine());
            Console.WriteLine("f number: ");
            fNumber = int.Parse(Console.ReadLine());
        }
        public void OutputStudent()
        {
            base.Output();
            Console.WriteLine($"Major: {major}, Group: {group}, F number: {fNumber}");
        }
    }
}
