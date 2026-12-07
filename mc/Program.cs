using System;

namespace mc;

class Ercek
{
    public string Nev;
    public int DarabIdo;
    public int SzenIdo;
}

class Program
{
    static int Mintak(Ercek[] tomb)
    {
        Ercek elso = new Ercek();
        elso.Nev = "Vasérc";
        elso.DarabIdo = 10;
        elso.SzenIdo = 80;

        Ercek masodik = new Ercek();
        masodik.Nev = "Rézérc";
        masodik.DarabIdo = 8;
        masodik.SzenIdo = 80;

        Ercek harmadik = new Ercek();
        harmadik.Nev = "Holdérc";
        harmadik.DarabIdo = 15;
        harmadik.SzenIdo = 60;

        tomb[0] = elso;
        tomb[1] = masodik;
        tomb[2] = harmadik;

        return 3;
    }

    static void Nevek(Ercek[] tomb, int db)
    {
        for (int i = 0; i < db; i++)
        {
            Console.WriteLine(tomb[i].Nev);
        }
    }

    static int Keres(Ercek[] tomb, int db, string nev)
    {
        string keresett = nev.Trim().ToLower();
        for (int i = 0; i < db; i++)
        {
            if (tomb[i].Nev.Trim().ToLower() == keresett)
            {
                return i;
            }
        }
        return -1;
    }

    static int Felvesz(Ercek[] tomb, int db)
    {
        if (db >= tomb.Length)
        {
            Console.WriteLine("Megtelt a lista.");
            return db;
        }

        Console.WriteLine("Add meg az új érc nevét!");
        string beolvasott = Console.ReadLine();
        string ujNev = beolvasott == null ? "" : beolvasott;
        while (string.IsNullOrWhiteSpace(ujNev) || Keres(tomb, db, ujNev) != -1)
        {
            Console.WriteLine("Add meg az új érc nevét!");
            beolvasott = Console.ReadLine();
            ujNev = beolvasott == null ? "" : beolvasott;
        }

        int darabIdo = SzamotKer("Egy darab olvasztási ideje másodpercben? (1-10000)", 1, 10000);
        int szenIdo = SzamotKer("Egy szén égési ideje másodpercben? (1-10000)", 1, 10000);

        Ercek uj = new Ercek();
        uj.Nev = ujNev.Trim();
        uj.DarabIdo = darabIdo;
        uj.SzenIdo = szenIdo;

        tomb[db] = uj;
        return db + 1;
    }

    static int SzamotKer(string kerdes, int min, int max)
    {
        int szam;
        Console.WriteLine(kerdes);
        while (!int.TryParse(Console.ReadLine(), out szam) || szam < min || szam > max)
        {
            Console.WriteLine(kerdes);
        }
        return szam;
    }

    static void Main(string[] args)
    {
        Ercek[] tomb = new Ercek[10];
        int db = Mintak(tomb);
        Nevek(tomb, db);
    }
}