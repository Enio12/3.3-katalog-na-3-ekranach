# Katalog (Zadanie 3.3)

Aplikacja desktopowa w Avalonia UI (.NET 8) do prowadzenia katalogu własnych zbiorów w pliku `katalog/dane/pozycje.txt` (`tytuł;rok;ocena`).

## Uruchomienie

```powershell
cd katalog
dotnet run
```

## Ekrany

1. **Lista pozycji** (`MainWindow.axaml`) — wczytuje pozycje z `dane/pozycje.txt`, zawiera przyciski `Szczegóły`, `Dodaj pozycję` oraz `Policz`.
2. **Szczegóły pozycji** (`ItemDetailsView.axaml`) — wyświetla tytuł, rok oraz ocenę wybranej pozycji i przycisk `Powrót`.
3. **Formularz dodawania** (`AddItemView.axaml`) — waliduje dane i dopisuje nową pozycję do `dane/pozycje.txt` w UTF-8.

## Wyniki testów `AGENTS.md` w świeżych sesjach

- **Pierwsze sprawdzenie świeżą sesją (2. ekran — szczegóły pozycji):** **0** złamanych reguł (wszystkie 7 początkowych reguł zostało dotrzymanych). Mimo to część zapisów okazała się zbyt ogólna do weryfikacji w diffie, więc doprecyzowano `AGENTS.md` przed 3. ekranem (m.in. limit 20 linii na metodę, brak MVVM i `{Binding}`, przełączanie przez `ScreenHost.Content`, dopisywanie do `dane/pozycje.txt`).
- **Ostatnie sprawdzenie świeżą sesją (3. ekran — formularz dodawania):** **0** złamanych reguł (wszystkie 8 doprecyzowanych reguł zostało dotrzymanych).

## Obsługa plików reguł w moim narzędziu (Google Antigravity)

- **Czy czyta `AGENTS.md`:** **Tak** — Antigravity automatycznie wykrywa i wczytuje plik `AGENTS.md` bez dodatkowej konfiguracji.
- **Nazwy plików z zasadami projektu:** `AGENTS.md` lub `GEMINI.md` (reguły zawsze aktywne), a także modułowe pliki `*.md` w folderze `.agents/rules/` (lub starszym `.agent/rules/`).
- **Gdzie muszą leżeć:** w katalogu roboczym projektu lub w dowolnym katalogu nadrzędnym aż do katalogu głównego repozytorium (zawierającego `.git`), opcjonalnie również w `.agents/AGENTS.md` / `.agents/GEMINI.md`; reguły globalne użytkownika znajdują się w `~/.gemini/AGENTS.md`, `~/.gemini/GEMINI.md` lub `~/.gemini/config/`.
- **Źródło w dokumentacji:** [Antigravity Docs — Rules](https://antigravity.google/docs/rules) (wersja Markdown: `https://antigravity.google/docs/rules.md`), sprawdzone dnia **2026-12-13**.
