using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _3.Feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> gyumolcs = new List<string>();


            using (StreamReader olvas = new StreamReader("gyumolcs.txt"))
            {
                while (!olvas.EndOfStream)
                {
                    gyumolcs.Add(olvas.ReadLine());

                    
                }

            }

            foreach (string item in gyumolcs)
            {
                if (item.Length > 5)
                {
                    using (StreamWriter iro = new StreamWriter("hosszunevek.txt"))
                    {
                        iro.WriteLine(item);
                    }
                    Console.WriteLine(item);
                }
            }

           Console.ReadLine();
        }
    }
}
