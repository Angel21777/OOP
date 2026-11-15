using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Danak_mps
{
    internal class Car
    {
        private int power;
        private string adress;
        private int year;
        private int eco;
        public Car()
        {
            this.power = 0;
            this.adress = "";
            this.year = 0;
            this.eco = 0;
        }
        public Car(int power, string adress, int year, int eco)
        {
            this.power = power;
            this.adress = adress;
            this.year = year;
            this.eco = eco;
        }
        public int Power
        {
            get { return power; }
            set { power = value; }
        }
        public string Adress
        {
            get { return adress; }
            set { adress = value; }
        }
        public int Year
        {
            get { return year; }
            set { year = value; }
        }
        public int Eco
        {
            get { return eco; }
            set { eco = value; }
        }
        public void Value()
        {
            Console.Write("Adress: ");
            adress = Console.ReadLine();
            Console.Write("Power: ");
            power = int.Parse(Console.ReadLine());
            Console.Write("Year: ");
            year = int.Parse(Console.ReadLine());
            Console.Write("Eco:");
            eco = int.Parse(Console.ReadLine());
        }
        public double KW()
        {
            double kwkoef = 0.75;
            double kwkoeficient = Power * kwkoef;
            double kwPrice = 0;
            if(kwkoeficient < 55)
            {
                kwPrice = kwkoeficient * 1.2;
            }
            else if(kwkoeficient >= 55 && kwkoeficient < 74)
            {
                kwPrice = kwkoeficient * 1.62;
            }
            else if(kwkoeficient >= 74 && kwkoeficient < 110)
            {
                kwPrice = kwkoeficient * 3.3;
            }
            else if(kwkoeficient >= 110 && kwkoeficient < 150)
            {
                kwPrice = kwkoeficient * 3.69;
            }
            else if(kwkoeficient >= 150 && kwkoeficient < 245)
            {
                kwPrice = kwkoeficient * 4.8;
            }
            else if(kwkoeficient >= 245)
            {
                kwPrice = kwkoeficient * 6.3;
            }
           // Console.WriteLine($"kw cena = {kwPrice:F2}");
            return kwPrice;
        }
        public double YearKoef()
        {
            double yearkoef = 0;
            int curent = 2026;
            int caryear = curent - Year;
            if (caryear < 5)//car is 5 years old * 2.3;
            {
                yearkoef = 2.3;
            }
            else if (caryear >= 5 && caryear < 10)//car is between 5 and 10 years old * 1.5;
            {
                yearkoef = 1.5;
            }
            else if (caryear >= 10 && caryear < 15)//car is between 10 and 15 years old * 1.3;
            {
                yearkoef = 1.3;
            }
            else if (caryear >= 15 && caryear < 20)//car is between 15 and 20 years old * 1;
            {
                yearkoef = 1;
            }
            else if (caryear >= 20)//car is older than 20 years * 1;
            {
                yearkoef = 1.1;
            }
            //Console.WriteLine($"Godishen koef = {yearkoef:f2}");
            return yearkoef;
        }
        public double EcoKoef()
        {
            double ecokoef = 0;
            switch (Eco)
            {
                case 1:
                    ecokoef = 1.4;
                    break;
                case 2:
                    ecokoef = 1.4;
                    break;
                case 3:
                    ecokoef = 1.1;
                    break;
                case 4:
                    ecokoef = 1;
                    break;
                case 5:
                    ecokoef = 0.6;
                    break;
                case 6:
                    ecokoef = 0.4;
                    break;
                default:
                    ecokoef = 1.4;
                    break;
            }
            //Console.WriteLine($"eco cena = {ecokoef:F2}");
            return ecokoef;
        }
        public void Print()
        {
            Console.WriteLine($"Razmer na danak na MPS = {KW() * YearKoef() * EcoKoef():F2}");
        }
    }
   
}
