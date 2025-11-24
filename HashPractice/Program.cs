using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable myHT = new Hashtable();

            myHT.Add(1, "Valerie");
            myHT.Add(2, "Jerie");
            myHT.Add(3, "Marie");
            myHT.Add(4, "Harlie");

            myHT.Remove(3);
            Console.WriteLine(myHT.Contains(2));
            Console.WriteLine(myHT.Contains(3));
            Console.WriteLine();

            Console.WriteLine(myHT.ContainsKey(1));
            Console.WriteLine(myHT.ContainsKey("1"));
            Console.WriteLine();

            Console.WriteLine(myHT.ContainsValue("Valerie"));
            Console.WriteLine(myHT.ContainsValue("Marie"));
            Console.WriteLine();

            Console.WriteLine("\t-Key-\t-Value-");
            foreach (DictionaryEntry i in myHT)
            {
                Console.WriteLine($"\t{i.Key}\t{i.Value}");

                
            }

            Console.ReadKey();
        }
    }
}
