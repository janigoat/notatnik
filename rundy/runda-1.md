# Runda 1 — sama prośba (zero-shot)

## Prośba (świeży wątek, jedno zdanie)

> Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
> zapisanych notatek. Notatki mają być zapisywane do pliku.

## Co powstało na dysku

Jeden plik `notatki.txt` w folderze projektu. Zapis dopisuje na końcu pliku,
jedna notatka = jedna linia `Tytuł: treść`, bez daty i bez pustych linii.
Kolejność: najstarsza notatka pierwsza.

Zapisane dwie notatki (Zakupy, potem Pomysł na projekt):

```text
Zakupy: mleko chleb
Pomysł na projekt: minutnik z historią sesji
```

Polskie znaki przeżyły (UTF-8 domyślnie w .NET), ale format, kolejność
i nagłówki są takie, jakimi „domyślił się” model — nie było ich w prośbie.
