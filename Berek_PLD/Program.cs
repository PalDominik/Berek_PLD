namespace Berek_PLD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Munkas> dolgozok = new List<Munkas>();

            using (StreamReader sr = new StreamReader("berek2020.txt"))
            {
                string fejlec = sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string[] adatok = sr.ReadLine().Split(';');
                    Munkas m = new Munkas(adatok[0], adatok[1], adatok[2], int.Parse(adatok[3]), int.Parse(adatok[4]));
                    dolgozok.Add(m);
                }
                
            }
            Console.WriteLine($"Dolgozók száma: {dolgozok.Count} fő");

            double atlag = dolgozok.Average(x => x.Ber) /1000.0;

            Console.WriteLine($"Bérek átlaga {atlag:F1} Ft");

            Console.Write("Kérek egy részleg nevet: ");
            string reszleg = Console.ReadLine();

            List<Munkas> reszlegDolgozok = dolgozok.Where(x => x.Reszleg == reszleg).ToList();

            if(reszlegDolgozok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen részleg a cégen belül!");
            }
            else
            {
                Munkas legdraggabb = reszlegDolgozok.OrderByDescending(x => x.Ber).First();
                Console.WriteLine("A legtöbbet kereső dolgozó a megadott részleges:");
                Console.WriteLine($"Név: {legdraggabb.Nev}");
                Console.WriteLine($"Neme: {legdraggabb.Neme}");
                Console.WriteLine($"Belépés: {legdraggabb.Belepes}");
                Console.WriteLine($"Bér: {legdraggabb.Ber:N0} Forint");            
            }

            Console.WriteLine("Statisztika:");

            var csoport = dolgozok.GroupBy(x => x.Reszleg);
            foreach (var emberek in csoport)
            {
                Console.WriteLine($"{emberek.Key} - {emberek.Count()} fő");
            }

        }
    }
}
