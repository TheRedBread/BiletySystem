using System.Text.Json;

namespace BiletySystem;
/******************************************************************************

Twoim zadaniem jest zaprojektowanie i zaimplementowanie programu konsolowego
umożliwiającego obsługę prostego systemu rezerwacji biletów na wydarzenia.
Program ma umożliwiać:
- dodawanie wydarzeń, 
- rezerwowanie biletów, 
- anulowanie rezerwacji, 
- wyświetlanie listy wydarzeń 
- zapisywanie danych do pliku tekstowego.

Wymagania funkcjonalne:
Klasa wydarzenie - zawiera informacje o pojedynczym wydarzeniu: 
- nazwa,
- data,
- liczba miejsc, 
- liczba zarezerwowanych już miejsc.
Klasa zawiera metody które:
- rezerwuje określoną liczbę miejsc, jeżeli są dostępne
- zwalnia określoną liczbę miejsc, jeśli rezerwacje istnieją,
- zwraca liczbę wolnych miejsc
- zwraca informacje o wydarzeniu w postaci tekstowej.

Klasa SystemRezerwacji - zarządza kolekcją obiektów typu Wydarzenie.
Zawiera metody:
- dodającą wydarzenie
- wyświetlającą wydarzenia
- wyszukującą wydarzenie po nazwie,
- zapisującą listę wydarzeń do pliku,
- wczytującą wydarzenia z pliku.

Wymagania niefunkcjonalne:
Program powinien podejmować zrozumiałą komunikację z użytkownikiem
Kod programu powinien być napisany obiektowo.
Program powinien być zapisany czytelnie, z zachowaniem zasad czystego formatowania kodu, 
należy stosować znaczące nazwy zmiennych, klasy i metod
Powinien sprawdzać poprawność danych (np. nie pozwalać zarezerwować więcej miejsc niż dostępne).
Program nie może się kończyć błędem – każda operacja powinna mieć czytelną informację zwrotną.

Zakres testów (co powinno działać):
1. Dodanie wydarzenia - Wydarzenie pojawia się w liście
2. Rezerwacja miejsc - Liczba zarezerwowanych wzrasta
3. Nadmierna rezerwacja - Komunikat: „Brak wystarczającej liczby miejsc”
4. Anulowanie rezerwacji - Liczba zarezerwowanych spada
5. Anulowanie zbyt wielu miejsc - Komunikat: „Nie można anulować więcej miejsc niż zarezerwowano”
6. Zapis do pliku - Plik istnieje i zawiera poprawne dane
7. Wczytanie z pliku - Wczytane wydarzenia pojawiają się w liście
8. Wyświetlenie listy - Każde wydarzenie widoczne z aktualnym stanem miejsc

Dokumantacja projektu:
Projekt powinien być umieszczony w repozytorium GitHub. Dokumentacja ma pokazywać strukturę projektu, 
opis klas, metod i przykładowe użycie programu.
Plik README.md
Dokumentacja powinna zawierać:
- Tytuł projektu – np. „System rezerwacji biletów"
- Opis projektu – krótki opis funkcjonalności programu.
- Instrukcję uruchomienia programu – jak skompilować i uruchomić w konsoli.
- Opis klas i metod – krótki opis każdej klasy i najważniejszych metod (co robi, jakie przyjmuje parametry, co zwraca).
- Przykładowe dane i użycie programu – np. dodanie wydarzenia, rezerwacja miejsc, wyświetlenie listy.
- Informacja o autorze – imię i nazwisko ucznia, data wykonania zadania.
- Można dodać screenshoty z działania programu
*******************************************************************************/
public class SystemRezerwacji
{
    public List<Wydarzenie> Wydarzenia { get; set; } = new();

    private const string SciezkaPliku = "wydarzenia.json";

    public void DodajWydarzenie(
        string nazwa,
        DateOnly data,
        int liczbaMiejsc)
    {
        Wydarzenia.Add(
            new Wydarzenie(nazwa, data, liczbaMiejsc)
        );
    }

    public void WyswietlWydarzenia()
    {
        if (Wydarzenia.Count == 0)
        {
            Console.WriteLine("Brak wydarzeń.");
            return;
        }

        for (int i = 0; i < Wydarzenia.Count; i++)
        {
            Console.WriteLine($"\n--- Wydarzenie {i + 1} ---");
            Console.WriteLine(Wydarzenia[i].InformacjeOWydarzeniu());
        }
    }

    public void WyswietlWydarzenia(List<Wydarzenie> wydarzenia)
    {
        if (wydarzenia.Count == 0)
        {
            Console.WriteLine("Brak wydarzeń.");
            return;
        }

        foreach (var wydarzenie in wydarzenia)
        {
            Console.WriteLine("\n--------------------");
            Console.WriteLine(wydarzenie.InformacjeOWydarzeniu());
        }
    }

    public List<Wydarzenie> WyszukajWydarzenia(string query)
    {
        return Wydarzenia
            .Where(w => w.Name.Contains(
                query,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void ZapiszWydarzenia()
    {
        try
        {
            string json = JsonSerializer.Serialize(
                Wydarzenia,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(SciezkaPliku, json);

            Console.WriteLine("Dane zostały zapisane do pliku.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd zapisu: {ex.Message}");
        }
    }

    public void WczytajWydarzenia()
    {
        try
        {
            if (!File.Exists(SciezkaPliku))
            {
                Console.WriteLine("Plik z danymi nie istnieje.");
                return;
            }

            string json = File.ReadAllText(SciezkaPliku);

            var wydarzenia =
                JsonSerializer.Deserialize<List<Wydarzenie>>(json);

            if (wydarzenia == null)
            {
                Console.WriteLine("Nie udało się odczytać danych.");
                return;
            }

            Wydarzenia = wydarzenia;

            Console.WriteLine("Dane zostały wczytane.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd odczytu: {ex.Message}");
        }
    }
}   
