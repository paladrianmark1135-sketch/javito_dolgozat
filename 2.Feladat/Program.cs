using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2.Feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>();
            

            using (StreamReader olvas = new StreamReader("szamok.txt"))
            {
                while (!olvas.EndOfStream)
                {
                    szamok.Add(int.Parse(olvas.ReadLine()));
                }
            }

            Console.WriteLine($"A számok átlaga: {szamok.Average()}");
            Console.ReadKey();
        }
    }
}
