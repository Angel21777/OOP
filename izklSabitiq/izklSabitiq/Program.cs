using System;

namespace izklSabitiq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                Console.Write("a = ");
                double a = int.Parse(Console.ReadLine());
                Console.Write("b = ");
                double b = int.Parse(Console.ReadLine());
                double result = a / b;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException e)
            {
                //Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally 
            {
                Console.WriteLine("Good buy!");
            }

        }
    }
}
