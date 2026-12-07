namespace Feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 1. Filmek hosszát tároló lista
             * - hozz létre egy filmek hosszát (percben) tároló listát az alábbi film hosszakkal:
             *      89, 125, 215, 102, 378, 101, 101, 86, 97, 187
             * - írd ki konzolra az összes filmhosszat a listából
             */
            Console.WriteLine("1.Feladat");

            List<int> Filmhossz = new List<int>() { 89, 125, 215, 102, 378, 101, 101, 86, 97, 187 };
            foreach (int hossz in Filmhossz)
            {
                Console.WriteLine($"{hossz}");
            }

            //2. írd ki, hogy hány 'film' van a lsitában
            Console.WriteLine("2.Feladat");

            int FilmSzam = Filmhossz.Count();

            Console.WriteLine($"Filmek száma:{FilmSzam}");

            //3. írd ki, hogy van-e 101 hosszú film a listában
            Console.WriteLine("3.Feladat");

            if (Filmhossz.Contains(101))
            {
                Console.WriteLine("Van 101p hosszú film a listában");
            }
            else
            {
                Console.WriteLine("Nincs 101p hosszú film");
            }

            //4. töröld ki a 101 hosszú filmet a listából és ezután írd ki újra a lista tartalmát és hogy jelenleg hány film van a listában
            Console.WriteLine("4. Feladat");

            Filmhossz.Remove(101);

            foreach (var hossz in Filmhossz)
            {
                Console.WriteLine($"Filmek:{hossz}");
            }

            //5. illeszd be a 2. helyre a '123' számot
            Console.WriteLine("5. Feladat");

            Filmhossz.Insert(1, 123);

            //6. keresd meg a '123' hosszú film indexét a listában és irasd ki a konzolra
            Console.WriteLine("6. Feladat");

            int Index = Filmhossz.IndexOf(123);
            Console.WriteLine(Index);

            //7. amit a 6-os feladatban kaptál indexet: töröld ki a számot ezen az indexen
            Console.WriteLine("7. Feladat");

            Filmhossz.RemoveAt(Index);

            //8. irasd ki a listában lévő elemeket
            Console.WriteLine("8. Feladat");

            foreach (var hossz in Filmhossz)
            {
                Console.WriteLine($"Filmek hossza: {hossz}");
            }

            //9. fordítsd meg a listában lévő elemek sorrendjét és írasd ki a konzolra újra a lista elemeit
            Console.WriteLine("9. Feladat");

            Filmhossz.Reverse();
            foreach (var hossz in Filmhossz)
            {
                Console.WriteLine($"Filmhossz:{hossz}");
            }

            //10. rendezd növekvő sorrendbe a lsta elemeit, és írd ki őkat a konzolra
            Console.WriteLine("10. Feladat");

            Filmhossz.Sort();
            foreach (var hossz in Filmhossz)
            {
                Console.WriteLine($"Filmhossz:{hossz}");
            }
        }
    }
}
