using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace kf_gokartt
{

    class Utils
    {
        public static string EkezetNelkul(string input)
        {
            string normalized = input.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
    public class Ember
    {
        public string vezeteknev;
        public string keresztnev;
        public DateTime szuletesi_ido;
        public string teloszam;
        public bool felnott;
        public string azon;
        public string email;
        public DateTime idopont;
        public int ora;
        public int vegora;


        public Ember(string vezeteknev, string keresztnev, DateTime szuletesi_ido, string teloszam, bool felnott, string azon, string email, DateTime idopont, int ora, int vegora)
        {
            this.vezeteknev = vezeteknev;
            this.keresztnev = keresztnev;
            this.szuletesi_ido = szuletesi_ido;
            this.teloszam = teloszam;
            this.felnott = felnott;
            this.azon = azon;
            this.email = email;
            this.idopont = idopont;
            this.ora = ora;
            this.vegora = vegora;
        }

        public override string ToString()
        {
            return $"{vezeteknev} {keresztnev}, Született: {szuletesi_ido:yyyy.MM.dd}, Tel: {teloszam}, Felnőtt: {felnott}, \nAzon: {azon}, Email: {email}, Időpont: {idopont:yyyy.MM.dd} {ora}-{vegora}";
        }


    }
        internal class Program
        {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string fejléc = "KF-Gokart-2025.09.15";
            Console.WriteLine(fejléc);
            for (int i = 0; i < fejléc.Length; i++) Console.Write("-");
            Console.WriteLine();

            Console.WriteLine("Üdvözöllek a KF GOkart pályán!");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣀⣤⣤⣄⣄⣀⣀⣀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⡴⠊⠉⠉⠉⠉⠉⣩⡷⠋⠉⠹⡛⢽⠢⣀⣀⡀⠀\r\n⢀⣀⣤⣴⠶⣾⣿⡿⠯⠯⣍⣙⣒⣲⠶⠶⠶⡿⢴⠧⠷⠒⣿⣏⠡⡤⠤⠯⡆\r\n⣿⣶⣒⡒⠛⠽⢯⣥⣶⣯⠭⡵⢊⣩⣭⣲⡂⡗⠈⠉⠉⠉⠉⡇⣼⣷⣿⣧⡇\r\n⣮⣍⣛⡛⠛⠛⠛⠛⠛⠘⡾⣴⣿⣿⣿⣿⣧⡇⠀⠀⠀⢀⣰⣠⡽⣿⣿⠟⠀\r\n⠾⠿⣶⣦⣭⣍⣹⣷⡄⡸⣹⣿⡿⣿⣻⣿⡿⠷⠶⠟⠛⠛⠉⠉⠓⠻⠟⠀⠀\r\n⠀⠀⠀⠉⠉⠁⠉⠛⠛⠛⠳⠿⢿⡿⠟⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
            Console.ForegroundColor= ConsoleColor.White;
            Console.WriteLine();


            Console.WriteLine("Adataok:");
            Console.WriteLine("Név: Kf-GOkart\nCím: 6100 Kiskunfélegyháza, valami út 67\nTelefonszám: 06701231234\nWeboldal domain: KF-GOkart.hu") ;
            Console.WriteLine() ;

            List<string> kn = new List<string>();
            string tartalom2 = File.ReadAllText("keresztnevek.txt");
            string[] nevek2 = tartalom2.Split(',');


            List<string> vk = new List<string>();
            string tartalom1 = File.ReadAllText("vezeteknevek.txt");
            string[] nevek1 = tartalom1.Split(',');

            foreach (var nev in nevek2)
            {
                string tisztanev = nev.Replace("'", "").Trim();
                kn.Add(tisztanev);
            }

            foreach (var nev in nevek1)
            {
                string tisztanev = nev.Replace("'", "").Trim();
                vk.Add(tisztanev);
            }



            Random rnd = new Random();
            int emberszam = rnd.Next(1, 151);
            List<Ember> emberek = new List<Ember>();

            DateTime kezdodatum = new DateTime(1926, 1, 1);
            DateTime vegdatum = new DateTime(2019, 1, 1);
            int napok = (vegdatum - kezdodatum).Days;

            DateTime kezdodatum2 = new DateTime(2025, 09, 22);
            DateTime vegdatum2 = new DateTime(2025, 10, 1);
            int napok2 = (vegdatum2 - kezdodatum2).Days;



            for (int i = 0; i < emberszam; i++)
            {
                string vezeteknev = vk[rnd.Next(vk.Count)];
                string keresztnev = kn[rnd.Next(kn.Count)];
                DateTime szuletesi_ido = kezdodatum.AddDays(rnd.Next(napok));
                string teloszam = $"+3670{rnd.Next(1000000, 9999999)}";
                bool felnott = (DateTime.Now - szuletesi_ido).TotalDays >= 365.25 * 18;
                string azon = $"GO-{Utils.EkezetNelkul(vezeteknev)}{Utils.EkezetNelkul(keresztnev)}-{szuletesi_ido.ToString("yyyyMMdd")}";
                string email = $"{Utils.EkezetNelkul(vezeteknev)}.{Utils.EkezetNelkul(keresztnev)}@gmail.com".ToLower();
                DateTime idopont = kezdodatum2.AddDays(rnd.Next(napok2));
                int ora = rnd.Next(8, 19);
                int vegora = (ora <= 18) ? ora + rnd.Next(1, 3) : ora - 1;


            Ember ember = new Ember(vezeteknev, keresztnev, szuletesi_ido, teloszam, felnott, azon, email, idopont, ora, vegora);
                emberek.Add(ember);

            }
            foreach (var ember in emberek)
            {
                Console.WriteLine(ember);
                Console.WriteLine();
                Console.WriteLine("---------------------------------------------------------------------------------------------------------");
                Console.WriteLine();
            }

            Console.WriteLine($"összes jelentkező: {emberszam}db");


            DateTime kezdDatum = new DateTime(2025, 9, 22);
            DateTime vegDatum = new DateTime(2025, 9, 30);

            int napokSzama = (vegDatum - kezdDatum).Days + 1;
            int orakSzama = 11;

            bool[,] foglalasok = new bool[napokSzama, orakSzama];


            foreach (var ember in emberek)
            {
               
                if (ember.idopont.Date >= kezdDatum && ember.idopont.Date <= vegDatum) // egyatalan bele esik e
                {
                    int napIndex = (ember.idopont.Date - kezdDatum).Days; // naphoz igazítja


                    int kezdoOraIndex = ember.ora - 8;  // ha pl 10 óratol van -8 az 2 és ez adja meg a tablazatba a masodik indexet ami a 10 óra
                    int vegOraIndex = ember.vegora - 8;


                    if (kezdoOraIndex < 0) kezdoOraIndex = 0;
                    if (vegOraIndex > orakSzama) vegOraIndex = orakSzama;// ne menjen tovabb

                    for (int oraIndex = kezdoOraIndex; oraIndex < vegOraIndex; oraIndex++) //elejetől végéig 
                    {
                        if (oraIndex >= 0 && oraIndex < orakSzama) //ellenorzi
                        {
                            foglalasok[napIndex, oraIndex] = true;
                        }
                    }
                }
            }

            Console.Write("Dátum      ");
            for (int i = 8; i <= 18; i++)
            {
                Console.Write($"\t{i}-{i + 1}");
            }
            Console.WriteLine();


            for (int nap = 0; nap < napokSzama; nap++)
            {
                DateTime aktNap = kezdDatum.AddDays(nap);
                Console.Write($"{aktNap:yyyy.MM.dd} ");

                for (int ora = 0; ora < orakSzama; ora++)
                {
                    if (foglalasok[nap, ora])
                    {
                        Console.ForegroundColor = ConsoleColor.Red;    
                        Console.Write("\t███");

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;  
                        Console.Write("\t███");
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.WriteLine();
                Console.WriteLine();
            }



            //Kérdezős része---------------------------------------------------------------------------------------------------------------------------------

            string valasz;
            Console.WriteLine("Admin felület: ");
            Console.WriteLine("X - új időpont rögzítése\nO - Már meglévő időpont változtatása\nExit - Kilépés ");
            Console.Write("Választás: ");
            valasz = Console.ReadLine();


            while (valasz != "Exit")
            {
                string vn1;
                string kn1;
                DateTime idop1;
                int ora1;
                int vegora1;


                if (valasz == "X")
                {
                    Console.Write("Az ember vezeték neve: ");
                    vn1 = Console.ReadLine();
                    Console.Write("Az ember kereszt neve: ");
                    kn1 = Console.ReadLine();
                    DateTime szuletesi_ido = kezdodatum.AddDays(rnd.Next(napok));
                    string teloszam = $"+3670{rnd.Next(1000000, 9999999)}";
                    bool felnott = (DateTime.Now - szuletesi_ido).TotalDays >= 365.25 * 18;
                    string azon = $"GO-{Utils.EkezetNelkul(vn1)}{Utils.EkezetNelkul(kn1)}-{szuletesi_ido.ToString("yyyyMMdd")}";
                    string email = $"{Utils.EkezetNelkul(vn1)}.{Utils.EkezetNelkul(kn1)}@gmail.com".ToLower();
                    Console.WriteLine("Írjon be egy időpontot[2025. 09. 22.- 2025. 09. 30.]:");
                    idop1 = Convert.ToDateTime(Console.ReadLine());
                    Console.WriteLine("Írjon be egy szabad kezdő órát a táblázat alapján: ");
                    ora1 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Írjon be egy szabad vég órát a táblázat alapján: ");
                    vegora1 = Convert.ToInt32(Console.ReadLine());


                    Ember ember = new Ember(vn1, kn1, szuletesi_ido, teloszam, felnott, azon, email, idop1, ora1, vegora1);
                    emberek.Add(ember);

                    emberszam += 1;


                     bool ervenyesIdopont = false;

                       while (!ervenyesIdopont)
                       {
                           Console.WriteLine("Ez az időpont már foglalt! Válassz másikat.");
                           Console.WriteLine();
                           Console.WriteLine("Írjon be egy időpontot [2025. 09. 22. - 2025. 09. 30.]:");
                           idop1 = Convert.ToDateTime(Console.ReadLine());
                           Console.WriteLine("Írjon be egy szabad kezdő órát a táblázat alapján: ");
                           ora1 = Convert.ToInt32(Console.ReadLine());
                           Console.WriteLine("Írjon be egy szabad vég órát a táblázat alapján: ");
                           vegora1 = Convert.ToInt32(Console.ReadLine());


                           int napIndex = (idop1.Date - kezdDatum).Days;
                           int kezdoOraIndex = ora1 - 8;
                           int vegOraIndex = vegora1 - 8;

                           bool foglalt = false;

                           for (int oraIndex = kezdoOraIndex; oraIndex < vegOraIndex; oraIndex++)
                            {
                                if (napIndex >= 0 && napIndex < napokSzama &&
                                    oraIndex >= 0 && oraIndex < orakSzama &&
                                    foglalasok[napIndex, oraIndex])
                                {
                                    foglalt = true;
                                    break;
                                }
                            }

                            if (foglalt)
                            {
                                Console.WriteLine();
                            }
                            else
                            {

                                int regiNapIndex = (ember.idopont.Date - kezdDatum).Days;
                                int regiKezdoOraIndex = ember.ora - 8;
                                int regiVegOraIndex = ember.vegora - 8;

                                for (int oraIndex = regiKezdoOraIndex; oraIndex < regiVegOraIndex; oraIndex++)
                                {
                                    if (regiNapIndex >= 0 && regiNapIndex < napokSzama &&
                                        oraIndex >= 0 && oraIndex < orakSzama)
                                    {
                                        foglalasok[regiNapIndex, oraIndex] = false;
                                    }
                                }


                                ember.idopont = idop1;
                                ember.ora = ora1;
                                ember.vegora = vegora1;

                                for (int oraIndex = kezdoOraIndex; oraIndex < vegOraIndex; oraIndex++)
                                {
                                    if (napIndex >= 0 && napIndex < napokSzama &&
                                        oraIndex >= 0 && oraIndex < orakSzama)
                                    {
                                        foglalasok[napIndex, oraIndex] = true;
                                    }
                                }

                                Console.WriteLine("Időpont sikeresen módosítva.");
                                ervenyesIdopont = true;
                            
                        }
                    }

                    Console.Write("Dátum      ");
                    for (int i = 8; i <= 18; i++)
                    {
                        Console.Write($"\t{i}-{i + 1}");
                    }
                    Console.WriteLine();

                    for (int nap = 0; nap < napokSzama; nap++)
                    {
                        DateTime aktNap = kezdDatum.AddDays(nap);
                        Console.Write($"{aktNap:yyyy.MM.dd} ");

                        for (int ora = 0; ora < orakSzama; ora++)
                        {
                            if (foglalasok[nap, ora])
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("\t███"); // foglalt
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.Write("\t███"); // sabad
                            }
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        Console.WriteLine();
                        Console.WriteLine();
                    }
                    Console.WriteLine("X - új időpont rögzítése\nO - Már meglévő időpont változtatása\nExit - Kilépés ");
                    Console.Write("Választás: ");
                    valasz = Console.ReadLine();

                }
                string azon1;
                DateTime idop2;
                int ora2;
                int vegora2;


                if (valasz == "O")
                {
                    Console.Write("Írjon be a változtatni kívánt időpont emberének azonosítóját\n[GO- kötelező | Teljes név ékezet nélkül | - | Születési dátum egyben]: ");
                    azon1 = Console.ReadLine().Trim().ToLower();
                    Console.WriteLine("Írjon be egy időpontot[2025. 09. 22.- 2025. 09. 30.]:");
                    idop2 = Convert.ToDateTime(Console.ReadLine());
                    Console.WriteLine("Írjon be egy szabad kezdő órát a táblázat alapján: ");
                    ora2 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Írjon be egy szabad vég órát a táblázat alapján: ");
                    vegora2 = Convert.ToInt32(Console.ReadLine());


                    var ember = emberek.FirstOrDefault(a => a.azon.Trim().ToLower() == azon1);
                    if (ember != null)
                    {
                        bool ervenyesIdopont = false;

                        while (!ervenyesIdopont)
                        {
                            Console.WriteLine("Ez az időpont már foglalt! Válassz másikat.");
                            Console.WriteLine();
                            Console.WriteLine("Írjon be egy időpontot [2025. 09. 22. - 2025. 09. 30.]:");
                            idop2 = Convert.ToDateTime(Console.ReadLine());
                            Console.WriteLine("Írjon be egy szabad kezdő órát a táblázat alapján: ");
                            ora2 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Írjon be egy szabad vég órát a táblázat alapján: ");
                            vegora2 = Convert.ToInt32(Console.ReadLine());
             

                            int napIndex = (idop2.Date - kezdDatum).Days;
                            int kezdoOraIndex = ora2 - 8;
                            int vegOraIndex = vegora2 - 8;

                            bool foglalt = false;

                            for (int oraIndex = kezdoOraIndex; oraIndex < vegOraIndex; oraIndex++)
                            {
                                if (napIndex >= 0 && napIndex < napokSzama &&
                                    oraIndex >= 0 && oraIndex < orakSzama &&
                                    foglalasok[napIndex, oraIndex])
                                {
                                    foglalt = true;
                                    break;
                                }
                            }

                            if (foglalt)
                            {
                                Console.WriteLine();
                            }
                            else
                            {

                                int regiNapIndex = (ember.idopont.Date - kezdDatum).Days;
                                int regiKezdoOraIndex = ember.ora - 8;
                                int regiVegOraIndex = ember.vegora - 8;

                                for (int oraIndex = regiKezdoOraIndex; oraIndex < regiVegOraIndex; oraIndex++)
                                {
                                    if (regiNapIndex >= 0 && regiNapIndex < napokSzama &&
                                        oraIndex >= 0 && oraIndex < orakSzama)
                                    {
                                        foglalasok[regiNapIndex, oraIndex] = false;
                                    }
                                }


                                ember.idopont = idop2;
                                ember.ora = ora2;
                                ember.vegora = vegora2;

                                for (int oraIndex = kezdoOraIndex; oraIndex < vegOraIndex; oraIndex++)
                                {
                                    if (napIndex >= 0 && napIndex < napokSzama &&
                                        oraIndex >= 0 && oraIndex < orakSzama)
                                    {
                                        foglalasok[napIndex, oraIndex] = true;
                                    }
                                }

                                Console.WriteLine("Időpont sikeresen módosítva.");
                                ervenyesIdopont = true;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Nem található ilyen azonosítóval rendelkező ember.");
                    }

                    Console.Write("Dátum      ");
                    for (int i = 8; i <= 18; i++)
                    {
                        Console.Write($"\t{i}-{i + 1}");
                    }
                    Console.WriteLine();

                    for (int nap = 0; nap < napokSzama; nap++)
                    {
                        DateTime aktNap = kezdDatum.AddDays(nap);
                        Console.Write($"{aktNap:yyyy.MM.dd} ");

                        for (int ora = 0; ora < orakSzama; ora++)
                        {
                            if (foglalasok[nap, ora])
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("\t███"); // foglalt
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.Write("\t███"); // sabad
                            }
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        Console.WriteLine();
                        Console.WriteLine();
                    }
                    Console.WriteLine("X - új időpont rögzítése\nO - Már meglévő időpont változtatása\nExit - Kilépés ");
                    Console.Write("Választás: ");
                    valasz = Console.ReadLine();


                }



            }



            Console.ReadLine();
        }
    }
}
