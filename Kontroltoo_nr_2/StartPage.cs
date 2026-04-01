using System;
using System.Collections.Generic;
using System.Text;

namespace Kontroltoo_nr_2
{
    class StartPage
    {
        static void Main()
        {
            while (true)
            {



                Console.WriteLine("                   ");
                Console.WriteLine("1 - Logi");
                Console.WriteLine("2 - Riik");
                Console.WriteLine("3 - Arvud");
                Console.WriteLine("4 - Autod");
                Console.WriteLine("0 - Välju");
                Console.WriteLine("-------------");
                Console.WriteLine("Sisesta teie valik: ");

                string v = Console.ReadLine();

                if (v == "1")
                {
                    Console.Write("Teade: ");
                    string text = Console.ReadLine();
                    AndmeFunktsioonid.KirjutaLogi(text);
                }
                else if (v == "2")
                {
                    AndmeFunktsioonid.RiigiOtsing();
                }
                else if (v == "3")
                {
                    var res = AndmeFunktsioonid.LoeJaArvuta();
                    Console.WriteLine(res.Item1);
                    Console.WriteLine(res.Item2);
                }
                else if (v == "4")
                {
                    Auto.HaldaAutosid();
                }

                else if (v == "0")
                {
                    Console.WriteLine("Väljun... ");
                    break;
                }

                else
                {
                    Console.WriteLine("----------------------");
                    Console.WriteLine("VIGA: Sisesta arv 0-4.");
                    Console.WriteLine("----------------------");
                }
            }
        }
    }
}