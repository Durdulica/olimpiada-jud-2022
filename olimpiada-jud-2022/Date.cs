using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace olimpiada_jud_2022
{
    public static class Date
    {
        public static List<Utilizator> CitireUtilizatori(string cale, List<string> erori)
        {
            List<Utilizator> utilizatori = new List<Utilizator>();
            var reader = new StreamReader(Path.Combine(cale, "utilizatori.txt"));

            string linie;
            int rand = 1;
            while((linie = reader.ReadLine()) != null)
            {
                string[] aux = linie.Split('#');
                if(aux.Length != 4)
                {
                    erori.Add("Randul " + rand + " la utilizatori gresit!");
                    continue;
                }

                utilizatori.Add(new Utilizator(rand, aux[0].Trim(), aux[1].Trim(), aux[2].Trim(), DateTime.Parse(aux[3].Trim())));
            }

            return utilizatori;
        }

        public static List<Harti> CitireHarti(string cale, List<string> erori)
        {
            List<Harti> harti = new List<Harti>();
            var reader = new StreamReader(Path.Combine(cale, "harti.txt"));
            string linie;
            int rand = 1;
            while((linie = reader.ReadLine()) != null)
            {
                string[] aux = linie.Split('#');
                if(aux.Length != 2)
                {
                    erori.Add("Randul " + rand + " la harti gresit!");
                    continue;
                }

                harti.Add(new Harti(rand, aux[0].Trim(), aux[1].Trim()));
            }

            return harti;
        }

        public static List<Masurare> CitireMasurari(string cale, List<Harti> harti, List<string> erori)
        {
            List<Masurare> masurari = new List<Masurare>();
            var reader = new StreamReader(Path.Combine(cale, "masurari.txt"));
            string linie;
            int rand = 1;
            while((linie = reader.ReadLine()) != null)
            {
                string[] aux = linie.Split('#');
                if(aux.Length != 5)
                {
                    erori.Add("Randul " + rand + " la masurari gresit!");
                    continue;
                }
               
                Harti harta = harti.Where(h => h.NumeHarta == aux[0]).FirstOrDefault();
                
                masurari.Add(new Masurare(rand, harta.IdHarta, Int32.Parse(aux[1].Trim()),
                    Int32.Parse(aux[2].Trim()), Int32.Parse(aux[3].Trim()),
                    DateTime.ParseExact(aux[4], "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)));
            }

            return masurari;
        }
    }
}
