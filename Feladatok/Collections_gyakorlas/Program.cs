namespace Collections_gyakorlas
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Gyumolcs alma = new Gyumolcs("alma", 0.4, "piros", 120);
            Gyumolcs korte = new Gyumolcs("korte", 0.3, "zöld", 120);
            Gyumolcs narancs = new Gyumolcs("narancs", 1.4, "narancssárga", 89);
            Gyumolcs banan = new Gyumolcs("banan", 0.8, "zöld", 45);
            Gyumolcs szilva = new Gyumolcs("szilva", 0.2, "piros", 100);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>()
    {
        alma, korte, narancs, banan, szilva
    };

            #region Elso feladat - legnagyobb/legkisebb

            Console.WriteLine("\nElső feladat");

            // 1. Minden gyümölcs neve, legnehezebb gyümölcs

            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Nev);
            }

            Gyumolcs legnehezebb = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly > legnehezebb.Suly)
                {
                    legnehezebb = gy;
                }
            }

            Console.WriteLine($"Legnehezebb: {legnehezebb.Nev}, súlya: {legnehezebb.Suly}");

            // 2. Minden gyümölcs súlya, legkönnyebb gyümölcs

            Console.WriteLine("\nGyümölcsök súlya:");

            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Suly);
            }

            Gyumolcs legkonnyebb = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < legkonnyebb.Suly)
                {
                    legkonnyebb = gy;
                }
            }

            Console.WriteLine($"Legkönnyebb: {legkonnyebb.Nev}, súlya: {legkonnyebb.Suly}");

            // 3. Minden gyümölcs neve és ára, legolcsóbb gyümölcs

            Console.WriteLine("\nGyümölcsök neve és ára:");

            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine($"{gy.Nev}: {gy.Ar} Ft");
            }

            Gyumolcs legolcsobb = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar < legolcsobb.Ar)
                {
                    legolcsobb = gy;
                }
            }

            Console.WriteLine($"Legolcsóbb: {legolcsobb.Nev}, ára: {legolcsobb.Ar} Ft");

            // 4. Minden gyümölcs neve és ára, legdrágább gyümölcsök
            // Több azonos legmagasabb ár esetén mindet kiírjuk.

            Console.WriteLine("\nLegdrágább gyümölcsök:");

            int legdragabbAr = gyumolcsok[0].Ar;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar > legdragabbAr)
                {
                    legdragabbAr = gy.Ar;
                }
            }

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar == legdragabbAr)
                {
                    Console.WriteLine($"{gy.Nev}: {gy.Ar} Ft");
                }
            }

            // 5. Két legkönnyebb gyümölcs

            Console.WriteLine("\nKét legkönnyebb gyümölcs:");

            List<Gyumolcs> rendezettGyumolcsok = new List<Gyumolcs>(gyumolcsok);

            rendezettGyumolcsok.Sort((a, b) => a.Suly.CompareTo(b.Suly));

            Console.WriteLine($"{rendezettGyumolcsok[0].Nev}: {rendezettGyumolcsok[0].Suly} kg");
            Console.WriteLine($"{rendezettGyumolcsok[1].Nev}: {rendezettGyumolcsok[1].Suly} kg");

            #endregion

            #region Masodik feladat - átlag számítás

            Console.WriteLine("\nMásodik feladat");

            // 1. Gyümölcsök átlag súlya

            double osszSuly = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszSuly += gy.Suly;
            }

            double atlagSuly = osszSuly / gyumolcsok.Count;

            Console.WriteLine($"Átlagos súly: {atlagSuly:F2} kg");

            // 2. Gyümölcsök átlag ára

            double osszAr = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszAr += gy.Ar;
            }

            double atlagAr = osszAr / gyumolcsok.Count;

            Console.WriteLine($"Átlagos ár: {atlagAr:F2} Ft");

            // 3. Piros gyümölcsök átlag ára

            double pirosOsszAr = 0;
            int pirosDarab = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Szin == "piros")
                {
                    pirosOsszAr += gy.Ar;
                    pirosDarab++;
                }
            }

            double pirosAtlagAr = pirosOsszAr / pirosDarab;

            Console.WriteLine($"Piros gyümölcsök átlagára: {pirosAtlagAr:F2} Ft");

            // 4. 1.0 súly alatti gyümölcsök átlag súlya

            double kisebbOsszSuly = 0;
            int kisebbDarab = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < 1.0)
                {
                    kisebbOsszSuly += gy.Suly;
                    kisebbDarab++;
                }
            }

            double kisebbAtlagSuly = kisebbOsszSuly / kisebbDarab;

            Console.WriteLine($"1 kg alatti gyümölcsök átlagos súlya: {kisebbAtlagSuly:F2} kg");

            #endregion
        }


        #region Harmadik feladat - beépített metódusok

        /*
         * Hozz létre egy új gyümölcsöt
         * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
         * Helyezd be a listában az utolsó előtti helyre
         * Írd ki, mi van a 4-es indexű helyen a listában
         */

        /*
         * Hozz létre egy új gyümölcsöt
         * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
         * Helyezd be a listában az utolsó helyre
         * Írd ki, mi van a 0 indexű helyen a listában
         */

        /*
         * Hozz létre 2 új gyümölcsöt, hozz létre egy új listát és helyezd bele a 2  gyümölcsöt.
         * Nézd meg mindkét listában, hogy benne van-e az 'alma' - az újban benne kell lennie, a régiben nem
         * Helyezd az új listát a régi végére
         * Írd ki, mi van a az utolsó és utolsó előtti indexű helyen a régi listában
         * 
         * Helyezd az új listát a régi listába megint, de most úgy, hogy a 2-es indexről kezdődve illeszd be
         */

        #endregion

        #region Negyedik feladat - dictionary kiírás

        Dictionary<string, Gyumolcs> kedvencGyumolcs = new Dictionary<string, Gyumolcs>()
            {
                ["béla"] = alma,
                ["jános"] = korte,
                ["géza"] = narancs,
                ["ildi"] = alma
            };

            /*
                Írd ki a kedvenc gyümölcs szótárban lévő összes ember nevét és a kedvenc gyümölcsük nevét
                Írd ki, hogy 'jános'-nak mi a kedvenc gyümölcse (a nevét)
                Változtasd meg 'jános' kedvenc gyümölcsét szilva-ra
             */

            /*
                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van
                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)
                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma
             */

            #endregion

            #region Otodik feladat - dictionary számolás

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos súlya
             */

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos ára
             */

            /*
                Írd ki a 'zöld' gyümölcsök átlagos árát és súlyát
             */

            /*
                Írd ki, hogy a dictionary-ben lévő gyümölcsök közül melyik a 2 legnehezebb
             */


            #endregion

            #region Hatodik feladat - dictionary beépitett metódus
            #endregion

            #region Hetedik feladat - dictionary listával
            #endregion
        }
    }
}
