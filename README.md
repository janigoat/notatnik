# Notatnik — zadanie 3.2 (cztery rundy próśb)

Aplikacja desktopowa w Avalonii (.NET 10): pole na tytuł, wielolinijkowe pole
na treść, przycisk „Zapisz” i lista zapisanych notatek. Notatki trafiają do
pliku `notatki.md` w folderze projektu.

## Jak uruchomić

```bash
cd notatnik
dotnet run
```

Wymagania: .NET SDK 10, szablon Avalonii 12. Bez dodatkowych bibliotek.

## Co jest w repozytorium

- `notatnik/` — projekt Avalonii (`MainWindow.axaml`, `MainWindow.axaml.cs`),
- `rundy/` — kopie plików, które powstały na dysku po każdej rundzie oraz
  po powtórce jednej z nich.

## Rundy próśb

Wszystkie rundy prosiły o tę samą aplikację; zmieniała się tylko prośba.
Każda runda ma własny commit, a jej wynik jest zapisany w `rundy/`.

| Runda | Co doszło do prośby | Plik wyniku | Efekt na dysku |
| --- | --- | --- | --- |
| 1 | nic — jedno zdanie | `runda-1.md` | `notatki.txt`, linie `Tytuł: treść`, najstarsza pierwsza |
| 2 | format wpisu | `runda-2.md` | `notatki.md`, nagłówki `## RRRR-MM-DD GG:MM — Tytuł`, najnowsza pierwsza |
| 3 | jeden przykład (one-shot) | `runda-3.md` | identyczny z rundą 2 |
| 4 | trzy różne przykłady (few-shot) | `runda-4.md` | identyczny z rundą 2, poprawnie przetestowane polskie znaki |
| 5 | prośba poprawiona przez model (meta-prompt) | `runda-5.md` | ten sam format, lepszy program (lista czyta plik, walidacja) |

Runda 1 nie trafiła na błąd z usuniętym `SaveFileDialog` — agent w ogóle nie
użył okna wyboru pliku, tylko zapisywał do stałej ścieżki.

Różnica między rundą 1 i 2 jest strukturalna i pochodzi wyłącznie z sześciu
linijek formatu dopisanych do prośby. Rundy 3 i 4 dały plik identyczny
z rundą 2 — format z opisu był już pełny, więc przykłady nie miały czego
doprecyzować. W rundzie 5 poprawiona prośba wygrała nie formatem, tylko
dopisanymi wymaganiami (wczytywanie notatek przy starcie, odrzucanie pustego
tytułu, przycinanie treści).

## Powtórka

Rundę 4 uruchomiłem drugi raz, bez żadnej zmiany w prośbie i w kodzie,
od czystego pliku (`rundy/runda-4-powtorka.md`).

**Co się różni:** wyłącznie znaczniki czasu w nagłówkach (13:05 → 13:06).
Układ, kolejność, treści i polskie znaki są identyczne.

**Ile z różnic między rundami 1–4 mogło wziąć się z tego zjawiska:** skoro
powtórka dała bajt w bajt ten sam plik poza minutami, różnica strukturalna
między rundami 1–4 nie mogła pochodzić z losowości modelu — pochodziła
z treści prośby; ale jedno uruchomienie to nadal nie pomiar i przy mniej
precyzyjnej prośbie losowość modelu potrafi zmienić wynik między próbami,
dlatego porównywałem pliki, a nie wrażenia z panelu.

## Rada ze strony Anthropic (spoza lekcji)

Z [Prompting best practices](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices)
(Anthropic, odczytane 2026-12-08), sekcja „Control the format of responses”,
punkt 1: **„Tell Claude what to do instead of what not to do”** — zamiast
zakazów pisz wprost, jakie zachowanie ma wystąpić.

Wymagania w rundzie 5 sformułowałem twierdząco („najnowsza notatka na górze”,
„lista pokazuje notatki już zapisane w pliku”) zamiast zakazów („nie dopisuj
na końcu”, „nie gub wpisów”) — agent nie musiał zgadywać, czego unikać,
i od razu trafił z zachowaniem listy po restarcie.

## Własną ręką: obsługa błędu zapisu

Przed zmianą: ustawiłem `notatki.md` na „tylko do odczytu” (`attrib +R`)
i spróbowałem zapisać notatkę. Aplikacja **zniknęła bez słowa** — proces
zakończył się kodem `-532462766` (0xE0434352, nieobsłużony wyjątek .NET),
a notatka przepadła razem z oknem.

Zmiana: linijka `File.WriteAllText(...)` w `MainWindow.axaml.cs` jest
owinięta w `try`/`catch (Exception ex)`, a pod przyciskiem zapisu doszła
kontrolka `StatusText`. Po zmianie:

- plik tylko do odczytu → okno zostaje, pod przyciskiem:
  „Nie udało się zapisać: Access to the path '…\notatki.md' is denied.”;
- zdjęta blokada, zapis jeszcze raz → „Zapisano”;
- pięć zapisów od czystego pliku → w pliku pięć wpisów, najnowszy pierwszy,
  polskie znaki (ąćęłńóśźż) bez zmian, nic nie zginęło;
- restart aplikacji → lista pokazuje wszystkie pięć notatek z pliku.

Czas: około 20 minut. Najtrudniejsze: zrozumienie, że wyjątek leci z wątku
UI i że po nieudanym zapisie nie wolno dopisywać notatki do listy ani
czyścić pól — dlatego aktualizacja interfejsu jest w `try`, po udanym zapisie.

## Czytanie zmian

Każdą zmianę wygenerowaną w ramach rund przeczytałem przed commitem
(`git diff` + build po każdej rundzie); dziesięć minut na czytanie zmian
należy do każdej budowy w tym module.
