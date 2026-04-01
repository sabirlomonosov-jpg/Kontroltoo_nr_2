using System;
using System.Collections.Generic;
using System.Text;

namespace Kontroltoo_nr_2
{
    class Auto
    {
        public string Mudel;
        public double KutuseKulu;
        public double OnKutust;

        public Auto(string mudel, double kutse, double op)
        {
            Mudel = mudel;
            KutuseKulu = kutse;
            OnKutust = op;
        }

        public double ArvutaSoiduulatus()
        {
            return OnKutust / KutuseKulu * 100;
        }


        // Ülesanne 5
        public static void HaldaAutosid()
        {
            List<Auto> list = new List<Auto>();

            list.Add(new Auto("Toyota", 5.5, 40));
            list.Add(new Auto("BMW", 8, 15));
            list.Add(new Auto("Audi", 6, 5));


            Auto max = list[0];

            foreach (Auto a in list)
            {
                if (a.ArvutaSoiduulatus() > max.ArvutaSoiduulatus())
                {
                    max = a;
                }
            }

            Console.WriteLine("Parim auto: " + max.Mudel);

            
            Console.WriteLine("Tankimist vajavad:");
            foreach (Auto a in list)
            {
                if (a.OnKutust < 10)
                {
                    Console.WriteLine(a.Mudel);
                }
            }

            
            StreamWriter sw = new StreamWriter("auto.txt");

            foreach (Auto a in list)
            {
                sw.WriteLine(a.Mudel);
            }

            sw.Close();
        }
    }
}
