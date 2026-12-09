# System rezerwacji biletów

## Opis projektu

System rezerwacji biletów to aplikacja konsolowa napisana w języku C#. Program umożliwia zarządzanie wydarzeniami oraz rezerwowanie i anulowanie miejsc.

### Główne funkcjonalności

- Dodawanie wydarzeń.
- Rezerwowanie biletów.
- Anulowanie rezerwacji.
- Wyświetlanie listy wydarzeń.
- Wyszukiwanie wydarzeń po nazwie.
- Zapisywanie danych do pliku JSON.
- Wczytywanie danych z pliku JSON.

## Struktura projektu

text

```text
BiletySystem/
├── Program.cs
├── Wydarzenie.cs
├── SystemRezerwacji.cs
├── wydarzenia.json
└── README.md
```

## Technologie

- C#
- .NET 8 lub nowszy
- System.Text.Json
- Programowanie obiektowe (OOP)

## Instrukcja uruchomienia

### 1\. Sklonowanie repozytorium

bash

```bash
git clone ADRES_REPOZYTORIUM
```

### 2\. Przejście do katalogu projektu

bash

```bash
cd BiletySystem
```

### 3\. Uruchomienie programu

bash

```bash
dotnet run
```

## Opis klas

### Klasa `Wydarzenie`

Odpowiada za przechowywanie informacji o pojedynczym wydarzeniu.

**Właściwości:**

- `Name` – nazwa wydarzenia.
- `Date` – data wydarzenia.
- `LiczbaMiejsc` – całkowita liczba miejsc.
- `LiczbaZajetychMiejsc` – liczba zarezerwowanych miejsc.
- `LiczbaWolnychMiejsc` – liczba dostępnych miejsc.

**Metody:**

- `ZarezerwujMiejsca(int ilosc)` – rezerwuje określoną liczbę miejsc, jeśli są dostępne.
- `ZwolnijMiejsca(int ilosc)` – anuluje określoną liczbę miejsc, jeśli istnieją rezerwacje.
- `InformacjeOWydarzeniu()` – zwraca informacje o wydarzeniu w postaci tekstowej.

### Klasa `SystemRezerwacji`

Odpowiada za zarządzanie kolekcją wydarzeń.

**Właściwości:**

- `Wydarzenia` – lista wszystkich wydarzeń.

**Metody:**

- `DodajWydarzenie()` – dodaje nowe wydarzenie.
- `WyswietlWydarzenia()` – wyświetla wszystkie wydarzenia.
- `WyszukajWydarzenia(string query)` – wyszukuje wydarzenia po nazwie.
- `ZapiszWydarzenia()` – zapisuje dane do pliku JSON.
- `WczytajWydarzenia()` – odczytuje dane z pliku JSON.

### Klasa `Program`

Odpowiada za obsługę menu konsolowego i komunikację z użytkownikiem.

Umożliwia wybór operacji, wprowadzanie danych i wyświetlanie komunikatów.

## Przykładowe użycie

1. Uruchom program.
2. Wybierz opcję dodawania wydarzenia.
3. Wprowadź nazwę, datę i liczbę miejsc.
4. Wybierz opcję rezerwacji.
5. Podaj numer wydarzenia oraz liczbę miejsc.
6. Wyświetl listę wydarzeń, aby sprawdzić aktualną liczbę wolnych miejsc.
7. Zapisz dane do pliku.

## Format zapisu danych

Dane wydarzeń zapisywane są w formacie JSON.

**Przykład zawartości pliku****`wydarzenia.json`****:**

json

```json
[
  {
    "Name": "Koncert",
    "Date": "2027-05-20",
    "LiczbaMiejsc": 100,
    "LiczbaZajetychMiejsc": 20
  }
]
```

## Autor

- **Imię i nazwisko:** Filip Schodnicki
- **Data wykonania:** 09.12.2026 

