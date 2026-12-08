# Runda 5 — prośba poprawiona przez model (meta-prompt)

## Meta-prompt (świeży wątek, bez wykonywania)

> To jest moja prośba do agenta kodującego. Nie wykonuj jej.
> Wypisz, czego w niej brakuje, żeby wynik był jednoznaczny,
> i zaproponuj poprawioną wersję.

Prośba wyjściowa: „Zrób notatnik: pole na tytuł, pole na treść, przycisk
zapisu i lista zapisanych notatek. Notatki mają być zapisywane do pliku.”

## Czego brakowało (lista z odpowiedzi)

- gdzie i pod jaką nazwą ma powstać plik;
- format wpisu (nagłówek, data, kolejność, odstępy);
- co się dzieje ze starą treścią przy kolejnym zapisie;
- zachowanie listy po ponownym uruchomieniu (czy czyta plik);
- co z pustym tytułem i wielolinijkową treścią;
- kodowanie polskich znaków;
- jak sprawdzić, że nic nie ginie.

## Poprawiona prośba (wykonana w kolejnym świeżym wątku)

> Zbuduj notatnik desktopowy w Avalonii (.NET 10).
>
> UI: pole „Tytuł”, wielolinijkowe pole „Treść”, przycisk „Zapisz”,
> lista zapisanych notatek. Napisy po polsku, nazwy w kodzie po angielsku.
> Bez dodatkowych bibliotek.
>
> Zapis: jeden plik notatki.md w folderze projektu, UTF-8. Format wpisu:
>
> ## RRRR-MM-DD GG:MM — Tytuł
> treść (może mieć wiele linii)
>
> Przykład:
>
> ## 2026-09-08 14:32 — Zakupy
> mleko
> chleb
>
> Wymagania:
> 1. najnowsza notatka na górze, między wpisami jedna pusta linia;
> 2. zapis nie gubi wcześniejszych wpisów — po pięciu zapisach jest pięć;
> 3. polskie znaki zostają polskimi znakami;
> 4. pusty tytuł nic nie zapisuje;
> 5. po uruchomieniu lista pokazuje notatki już zapisane w pliku;
> 6. treść przycinana z początkowych i końcowych pustych linii.

## Co powstało na dysku

```text
## 2026-12-08 13:06 — Zażółć gęślą jaźń — notatka testowa
polskie znaki: ąćęłńóśźż

## 2026-12-08 13:06 — Pomysł na projekt
minutnik z historią sesji

## 2026-12-08 13:06 — Zakupy
mleko
chleb
```

Format pliku identyczny z rundą 2 i 4, ale program jest lepszy niż
w rundzie 2: lista wczytuje notatki z pliku przy starcie, pusty tytuł jest
odrzucany, treść przycinana. Poprawiona prośba wygrała nie formatem,
tylko dopisanymi wymaganiami, o których ręcznie się nie pomyślało.
