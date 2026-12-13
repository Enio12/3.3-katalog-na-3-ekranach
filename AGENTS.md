# Katalog — zasady projektu
- Interfejs po polsku; nazwy plików, klas, właściwości i metod po angielsku.
- Jeden ekran to jeden plik `.axaml` (`UserControl`) i jeden plik `.axaml.cs`.
- Przełączanie ekranów realizuj wprost przez podmianę `ScreenHost.Content` w `MainWindow`.
- Nie dodawaj pakietów NuGet spoza szablonu, nie używaj MVVM ani `{Binding}` — logika wyłącznie w code-behind.
- Dane wczytuj i dopisuj wyłącznie do pliku `dane/pozycje.txt` w formacie `tytuł;rok;ocena`.
- Wszystkie pliki zapisuj w UTF-8.
- Nie zmieniaj `Program.cs`, `App.axaml` ani `katalog.csproj`, jeśli zadanie tego nie wymaga.
- Każda metoda robi jedną rzecz i ma maksymalnie 20 linii.
