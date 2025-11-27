using System;
using System.Collections.Generic;
using System.Linq;

namespace PrimtenyezosFeladat
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Adjon meg egy szamot: ");
            int szam = Convert.ToInt32(Console.ReadLine());
            List<int> szamok = new List<int>();
            for (int i = 2; i <= szam;i++)
            {
                while(szam % i == 0)
                {
                    szamok.Add(i);
                    szam/=i;
                }
            }
            for (int i = 0; i < szamok.Count; i++)
            {
                if (i < szamok.Count - 1 && szamok[i] == szamok[i + 1])
                {
                    Console.Write(szamok[i] + "^");
                }
                else
                {
                    Console.Write(szamok[i]);
                    if (i < szamok.Count - 1) Console.Write("*");
                }

            }
            
        }
    }
}
