namespace olimpiada_jud_2022
{
    public class Harti
    {
        public int IdHarta { get; set; }
        public string NumeHarta {  set; get; }
        public string FisierHarta { set; get; }

        public Harti(int idHarta, string numeHarta, string fisierHarta)
        {
            IdHarta = idHarta;
            NumeHarta = numeHarta;
            FisierHarta = fisierHarta;
        }
    }
}
