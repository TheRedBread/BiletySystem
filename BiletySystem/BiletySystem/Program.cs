using BiletySystem;

class Program
{
    private static SystemRezerwacji systemRezerwacji = new();

    static void Main()
    {
        systemRezerwacji.WczytajWydarzenia();

        bool dziala = true;

        while (dziala)
        {
            dziala = Menu();
        }
    }

    static bool Menu()
    {
        Console.WriteLine("\n========== SYSTEM REZERWACJI BILETÓW ==========");
        Console.WriteLine("1. Dodaj wydarzenie");
        Console.WriteLine("2. Zarezerwuj bilety");
        Console.WriteLine("3. Anuluj rezerwację");
        Console.WriteLine("4. Wyświetl wydarzenia");
        Console.WriteLine("5. Wyszukaj wydarzenie");
        Console.WriteLine("6. Zapisz dane");
        Console.WriteLine("0. Wyjście");
        Console.Write("\nWybierz opcję: ");

        string? wybor = Console.ReadLine();

        switch (wybor)
        {
            case "1":
                DodajWydarzenie();
                break;

            case "2":
                ZarezerwujBilet();
                break;

            case "3":
                AnulujRezerwacje();
                break;

            case "4":
                systemRezerwacji.WyswietlWydarzenia();
                break;

            case "5":
                WyszukajWydarzenie();
                break;

            case "6":
                systemRezerwacji.ZapiszWydarzenia();
                break;

            case "0":
                systemRezerwacji.ZapiszWydarzenia();
                Console.WriteLine("Do zobaczenia!");
                return false;

            default:
                Console.WriteLine("Nieprawidłowa opcja.");
                break;
        }
        return true;
    }

    static int PobierzLiczbe(string komunikat)
    {
        while (true)
        {
            Console.Write(komunikat);

            if (int.TryParse(Console.ReadLine(), out int liczba))
                return liczba;

            Console.WriteLine("Podaj poprawną liczbę całkowitą.");
        }
    }

    static void DodajWydarzenie()
    {
        Console.Write("\nNazwa wydarzenia: ");
        string? nazwa = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nazwa))
        {
            Console.WriteLine("Nazwa nie może być pusta.");
            return;
        }

        Console.Write("Data wydarzenia (rrrr-MM-dd): ");

        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly data))
        {
            Console.WriteLine("Nieprawidłowa data.");
            return;
        }

        int liczbaMiejsc = PobierzLiczbe("Liczba miejsc: ");

        try
        {
            systemRezerwacji.DodajWydarzenie(
                nazwa,
                data,
                liczbaMiejsc
            );

            Console.WriteLine("Wydarzenie zostało dodane.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static int WybierzWydarzenie()
    {
        if (systemRezerwacji.Wydarzenia.Count == 0)
        {
            Console.WriteLine("Brak wydarzeń.");
            return -1;
        }

        systemRezerwacji.WyswietlWydarzenia();

        int wybor = PobierzLiczbe(
            "\nPodaj numer wydarzenia: "
        );

        if (wybor < 1 ||
            wybor > systemRezerwacji.Wydarzenia.Count)
        {
            Console.WriteLine("Nieprawidłowy numer wydarzenia.");
            return -1;
        }

        return wybor - 1;
    }

    static void ZarezerwujBilet()
    {
        int index = WybierzWydarzenie();

        if (index == -1)
            return;

        int ilosc = PobierzLiczbe("Ile miejsc zarezerwować? ");

        if (systemRezerwacji.Wydarzenia[index]
            .ZarezerwujMiejsca(ilosc))
        {
            Console.WriteLine("Rezerwacja została wykonana.");
        }
        else
        {
            Console.WriteLine("Brak wystarczającej liczby miejsc.");
        }
    }

    static void AnulujRezerwacje()
    {
        int index = WybierzWydarzenie();

        if (index == -1)
            return;

        int ilosc = PobierzLiczbe("Ile miejsc anulować? ");

        if (systemRezerwacji.Wydarzenia[index]
            .ZwolnijMiejsca(ilosc))
        {
            Console.WriteLine("Rezerwacja została anulowana.");
        }
        else
        {
            Console.WriteLine(
                "Nie można anulować więcej miejsc niż zarezerwowano."
            );
        }
    }

    static void WyszukajWydarzenie()
    {
        Console.Write("Podaj nazwę wydarzenia: ");
        string? query = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(query))
        {
            Console.WriteLine("Podaj nazwę do wyszukania.");
            return;
        }

        var wyniki = systemRezerwacji.WyszukajWydarzenia(query);

        if (wyniki.Count == 0)
        {
            Console.WriteLine("Nie znaleziono wydarzeń.");
            return;
        }

        systemRezerwacji.WyswietlWydarzenia(wyniki);
    }

}