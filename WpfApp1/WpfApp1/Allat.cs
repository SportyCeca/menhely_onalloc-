using System;

namespace WpfApp1
{
    class Allat
    {
        public string Nev { get; set; }
        public string Faj { get; set; }
        public string Fajta { get; set; }
        public int Kor { get; set; }
        public double Suly { get; set; }

        public Allat(string nev, string faj, string fajta, int kor, double suly)
        {
            Nev = nev;
            Faj = faj;
            Fajta = fajta;
            Kor = kor;
            Suly = suly;
        }

        public override string ToString()
        {
            return Nev + " , " + Faj + " , " + Fajta + " , " + Kor + " ," + Suly + " kg";
        }
    }
}