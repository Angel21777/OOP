using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Person
{
    internal class Person
    {
        protected string name;
        protected int egn;
        protected int idCard;
        public Person() 
        {
        
        }
        public Person(string name,  int egn, int idCard)
        {
            this.name = name;
            this.egn = egn;
            this.idCard = idCard;
        }
        public string Name
        { 
          get { return name; } 
          set { name = value; }        
        }
        public  int Egn 
        { 
          get { return egn; }
          set { egn = value; } 
        }
        public int IdCard
        {
            get { return idCard;}     
            set { idCard = value; }
        }
        public void Input()
        {
            Console.Write("Name: ");
            name = Console.ReadLine();
            Console.Write("EGN: ");
            egn = (int)Int128.Parse(Console.ReadLine());
            Console.Write("Id Card number: ");
            idCard = int.Parse(Console.ReadLine());
        }
        public void Output()
        {
            Console.WriteLine($"Name: {name}, EGN: {egn}, Id card nymber: {idCard}");
        }
    }
}
