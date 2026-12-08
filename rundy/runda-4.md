# Runda 4 — trzy przykłady (few-shot)

## Prośba

Wszystko jak w rundzie 2 plus trzy przykładowe wpisy, celowo różne:
jednolinijkowy, wielolinijkowy oraz z polskimi znakami i myślnikiem
w tytule:

> Plik ma wyglądać dokładnie tak:
>
> ## 2026-09-08 14:32 — Zakupy
> mleko
>
> ## 2026-09-07 21:05 — Plan na weekend
> sobota: basen
> niedziela: spacer
>
> ## 2026-09-06 08:40 — Zażółć gęślą jaźń — notatka testowa
> polskie znaki: ąćęłńóśźż

## Co powstało na dysku

Zapisane trzy notatki (dwie jak wcześniej + test polskich znaków):

```text
## 2026-12-08 13:05 — Zażółć gęślą jaźń — notatka testowa
polskie znaki: ąćęłńóśźż

## 2026-12-08 13:05 — Pomysł na projekt
minutnik z historią sesji

## 2026-12-08 13:05 — Zakupy
mleko
chleb
```

Struktura dokładnie jak w przykładach: `## RRRR-MM-DD GG:MM — Tytuł`,
treść pod spodem, jedna pusta linia między wpisami, najnowsza notatka
pierwsza. Polskie znaki (ąćęłńóśźż) są polskimi znakami — plik zapisany
w UTF-8. Nic już nie było do poprawiania w formacie.
