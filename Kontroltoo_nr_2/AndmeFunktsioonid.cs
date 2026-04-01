using System;
using System.Collections.Generic;
using System.Text;

namespace Kontroltoo_nr_2
{
    internal class AndmeFunktsioonid
    {
        // Ülesanne 1
        public static void KirjutaLogi(string text)
        {
            StreamWriter sw = new StreamWriter("logi.txt", true);
            sw.WriteLine($"[ {DateTime.Now} ] - " + text);
            sw.Close();
        }

        // Ülesanne 2
        public static void RiigiOtsing()
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();

            dict.Add("EE", "Eesti");
            dict.Add("FI", "Soome");
            dict.Add("DE", "Saksamaa");

            Console.Write("Sisesta kood: ");
            string kood = Console.ReadLine();

            if (dict.ContainsKey(kood))
            {
                Console.WriteLine(dict[kood]);
            }
            else
            {
                Console.Write("Lisa riik: ");
                string nimi = Console.ReadLine();
                dict.Add(kood, nimi);
            }

            foreach (var i in dict)
            {
                Console.WriteLine(i.Key + " - " + i.Value);
            }
        }

        // Ülesanne 3
        public static Tuple<int, double> LoeJaArvuta()
        {
            try
            {
                string file = File.ReadAllText("arvud.txt");
                string[] koma = file.Split(',');

                int sum = 0;

                for (int i = 0; i < koma.Length; i++)
                {
                    sum += int.Parse(koma[i]);
                }

                double avg = (double)sum / koma.Length;

                return Tuple.Create(sum, avg);
            }
            catch
            {
                Console.WriteLine("-----------------");
                Console.WriteLine("VIGA: Fail puudub");
                Console.WriteLine("-----------------");
                return Tuple.Create(0, 0.0);
            }
        }
    }
}
