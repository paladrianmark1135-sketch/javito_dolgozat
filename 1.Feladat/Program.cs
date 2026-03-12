using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _1.Feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (StreamWriter iro = new StreamWriter("doga.txt"))
            {
                iro.WriteLine("Szeretem megismételni a gyakorlati munkákat!");
            }
        }
    }
}
