using System;

namespace olimpiada_jud_2022
{
    public class Utilizator
    {
        public int IdUtilizator {  get; set; }
        public string NumeUtilizator { get; set; }
        public string Parola { get; set; }
        public string EmailUtilizator { get; set; }
        public DateTime UltimaUtilizare {  get; set; }

        public Utilizator(int idUtilizator, string numeUtilizator, string parola, string emailUtilizator, DateTime ultimaUtilizare)
        {
            IdUtilizator = idUtilizator;
            NumeUtilizator = numeUtilizator;
            Parola = parola;
            EmailUtilizator = emailUtilizator;
            UltimaUtilizare = ultimaUtilizare;
        }

        public override string ToString() => NumeUtilizator + "#" + Parola + "#" + EmailUtilizator + "#" + UltimaUtilizare.ToString("dd/MM/yyyy HH:mm");
    }
}
