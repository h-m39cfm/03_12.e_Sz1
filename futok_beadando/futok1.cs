using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace futok
{
    internal class futok1
    {
        public string Rajtszam { get; set; }
        public string Nev { get; set; }
        public DateTime SzuletesiDatum { get; set; }
        public string Orszag { get; set; }
        public string Idoeredmeny { get; set; }

        // Automatically calculates age from birth date
        public int Eletkor
        {
            get
            {
                int age = DateTime.Now.Year - SzuletesiDatum.Year;
                if (DateTime.Now < SzuletesiDatum.AddYears(age)) age--;
                return age;
            }
        }

        // Converts the "40:05.18" string into a TimeSpan so we can sort accurately
        public TimeSpan IdoSpan
        {
            get
            {
                // Format in txt is mm:ss.ff -> prepend "00:" for hours
                return TimeSpan.Parse("00:" + Idoeredmeny);
            }
        }

        public futok1(string sor)
        {
            string[] adatok = sor.Split(';');
            Rajtszam = adatok[0];
            Nev = adatok[1];
            SzuletesiDatum = DateTime.ParseExact(adatok[2], "yyyy.MM.dd", null);
            Orszag = adatok[3];
            Idoeredmeny = adatok[4];
        }
    }
}
    

