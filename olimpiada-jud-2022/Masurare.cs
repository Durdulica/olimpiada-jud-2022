using System;

namespace olimpiada_jud_2022
{
    public class Masurare
    {
        public int IdMasurare { get; set; }
        public int IdHarta { get; set; }
        public int PozitieX { get; set; }
        public int PozitieY { get; set; }
        public double ValoareMasurare { get; set; }
        public DateTime DataMasurare { get; set; }

        public Masurare(int idMasurare, int idHarta, int pozitieX, int pozitieY, double valoareMasurare, DateTime dataMasurare)
        {
            IdMasurare = idMasurare;
            IdHarta = idHarta;
            PozitieX = pozitieX;
            PozitieY = pozitieY;
            ValoareMasurare = valoareMasurare;
            DataMasurare = dataMasurare;
        }
    }
}
