using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.Marshalling;
namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            int y = 3;
            Console.WriteLine("Skriv in ditt lösernord");
            do
            {
                string x= Console.ReadLine();
                if (x == "hemligt")
                {
                    y = 0;
                }
                else
                {
                    y = 1;
                    Console.WriteLine("försök ingen");
                }

            } while  (y!=0);
        }
    }
}