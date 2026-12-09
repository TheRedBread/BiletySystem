
namespace BiletySystem;

public class Wydarzenie
{
    public string Name { get; set; } = "";
    public DateOnly Date { get; set; }
    public int LiczbaMiejsc { get; set; }
    public int LiczbaZajetychMiejsc { get; set; }

    public int LiczbaWolnychMiejsc =>
        LiczbaMiejsc - LiczbaZajetychMiejsc;

    // Konstruktor bezparametrowy dla JSON
    public Wydarzenie()
    {
    }

    // Konstruktor używany podczas dodawania wydarzenia
    public Wydarzenie(string nazwa, DateOnly data, int liczbaMiejsc)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
            throw new ArgumentException("Nazwa nie może być pusta.");

        if (liczbaMiejsc <= 0)
            throw new ArgumentException("Liczba miejsc musi być większa od 0.");

        Name = nazwa;
        Date = data;
        LiczbaMiejsc = liczbaMiejsc;
        LiczbaZajetychMiejsc = 0;
    }

    public bool ZarezerwujMiejsca(int ilosc)
    {
        if (ilosc <= 0 || ilosc > LiczbaWolnychMiejsc)
            return false;

        LiczbaZajetychMiejsc += ilosc;
        return true;
    }

    public bool ZwolnijMiejsca(int ilosc)
    {
        if (ilosc <= 0 || ilosc > LiczbaZajetychMiejsc)
            return false;

        LiczbaZajetychMiejsc -= ilosc;
        return true;
    }

    public string InformacjeOWydarzeniu()
    {
        return
            $"Nazwa: {Name}\n" +
            $"Data: {Date:dd.MM.yyyy}\n" +
            $"Liczba miejsc: {LiczbaMiejsc}\n" +
            $"Zarezerwowane miejsca: {LiczbaZajetychMiejsc}\n" +
            $"Wolne miejsca: {LiczbaWolnychMiejsc}";
    }
}
