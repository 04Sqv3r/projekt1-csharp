// System ekspertowy: diagnostyka usterek komputera
// Plik 1: baza wiedzy (pytania i reguły) oraz silnik wnioskowania.
// Wnioskowanie: łańcuch w przód (forward chaining).

namespace SystemEkspertowy
{
    // Jedna reguła: JEŻELI (warunki) TO (wniosek)
    public class Regula
    {
        public string Id { get; }
        public Dictionary<string, bool> Jezeli { get; }   // fakt -> wymagana wartość
        public string To { get; }                         // nazwa faktu lub diagnozy
        public bool JestDiagnoza { get; }                 // false = fakt pośredni
        public string Zalecenie { get; }

        public Regula(string id, Dictionary<string, bool> jezeli, string to,
                      bool jestDiagnoza, string zalecenie = "")
        {
            Id = id;
            Jezeli = jezeli;
            To = to;
            JestDiagnoza = jestDiagnoza;
            Zalecenie = zalecenie;
        }
    }

    // Wynik jednego przebiegu wnioskowania
    public class Wynik
    {
        public Dictionary<string, bool> Fakty { get; } = new();   // odpowiedzi + fakty pośrednie
        public List<string> Odpalone { get; } = new();            // id odpalonych reguł
        public List<Regula> Diagnozy { get; } = new();            // znalezione diagnozy
        public string? NastepnePytanie { get; set; }              // nazwa faktu do zapytania
        public string Dlaczego { get; set; } = "";                // uzasadnienie pytania
    }

    // Baza wiedzy
    public static class BazaWiedzy
    {
        public static readonly Dictionary<string, string> Pytania = new()
        {
            ["nic_sie_nie_dzieje"] = "Czy po wciśnięciu przycisku zasilania nic się nie dzieje (brak diod i szumu wentylatorów)?",
            ["kabel_zasilania_ok"] = "Czy kabel zasilający i listwa działają (sprawdzone na innym urządzeniu)?",
            ["wentylatory_kreca_sie"] = "Czy wentylatory kręcą się po włączeniu komputera?",
            ["brak_obrazu"] = "Czy monitor nie pokazuje żadnego obrazu?",
            ["monitor_dziala_gdzie_indziej"] = "Czy monitor działa poprawnie po podłączeniu do innego urządzenia?",
            ["sygnaly_dzwiekowe"] = "Czy komputer wydaje powtarzające się sygnały dźwiękowe (piski) przy starcie?",
            ["wylacza_pod_obciazeniem"] = "Czy komputer wyłącza się lub restartuje podczas gier albo cięższych zadań?",
            ["glosne_wentylatory"] = "Czy wentylatory pracują bardzo głośno, a obudowa jest gorąca?",
            ["niebieski_ekran"] = "Czy pojawia się niebieski ekran błędu (BSOD)?",
            ["po_aktualizacji"] = "Czy problem zaczął się po aktualizacji systemu lub sterowników?",
            ["system_wolny"] = "Czy system działa bardzo wolno?",
            ["dysk_klika"] = "Czy z dysku twardego słychać klikanie lub zgrzytanie?",
            ["dysk_pelny"] = "Czy dysk systemowy jest zapełniony w ponad 90%?",
            ["ram_zajety"] = "Czy Menedżer zadań pokazuje zużycie pamięci RAM powyżej 90%?",
            ["brak_internetu"] = "Czy komputer nie ma dostępu do internetu?",
            ["inne_urzadzenia_maja_net"] = "Czy inne urządzenia w tej samej sieci mają dostęp do internetu?",
            ["karta_sieciowa_widoczna"] = "Czy karta sieciowa jest widoczna w Menedżerze urządzeń bez błędów?",
            ["brak_dzwieku"] = "Czy komputer nie odtwarza dźwięku?",
            ["glosniki_wlaczone"] = "Czy głośniki są włączone, a głośność nie jest wyciszona?",
        };

        // Pomocnicze skróty do zapisu reguł
        private static Dictionary<string, bool> W(params (string fakt, bool wartosc)[] warunki)
            => warunki.ToDictionary(w => w.fakt, w => w.wartosc);

        private static Regula Diagnoza(string id, Dictionary<string, bool> jezeli, string to, string zalecenie)
            => new Regula(id, jezeli, to, true, zalecenie);

        private static Regula Fakt(string id, Dictionary<string, bool> jezeli, string to)
            => new Regula(id, jezeli, to, false);

        public static readonly List<Regula> Reguly = new()
        {
            // --- zasilanie ---
            Diagnoza("R1", W(("nic_sie_nie_dzieje", true), ("kabel_zasilania_ok", false)),
                "Uszkodzony kabel zasilający lub listwa",
                "Wymień kabel lub podłącz komputer do innego gniazdka."),
            Diagnoza("R2", W(("nic_sie_nie_dzieje", true), ("kabel_zasilania_ok", true)),
                "Awaria zasilacza (PSU) lub płyty głównej",
                "Sprawdź zasilacz na innym komputerze lub podłącz sprawdzony zasilacz zastępczy."),

            // --- brak obrazu ---
            Fakt("R3", W(("nic_sie_nie_dzieje", false), ("wentylatory_kreca_sie", true), ("brak_obrazu", true)),
                "problem_z_obrazem"),
            Diagnoza("R4", W(("problem_z_obrazem", true), ("monitor_dziala_gdzie_indziej", false)),
                "Uszkodzony monitor lub kabel wideo",
                "Wymień kabel HDMI/DisplayPort i przetestuj inny monitor."),
            Diagnoza("R5", W(("problem_z_obrazem", true), ("monitor_dziala_gdzie_indziej", true), ("sygnaly_dzwiekowe", true)),
                "Błąd pamięci RAM lub karty graficznej (kody POST)",
                "Wyjmij i ponownie osadź moduły RAM, wyczyść styki, przetestuj każdy moduł osobno."),
            Diagnoza("R6", W(("problem_z_obrazem", true), ("monitor_dziala_gdzie_indziej", true), ("sygnaly_dzwiekowe", false)),
                "Uszkodzona karta graficzna lub źle osadzone podzespoły",
                "Osadź ponownie kartę graficzną, spróbuj z wbudowaną grafiką procesora."),

            // --- przegrzewanie i niestabilność ---
            Fakt("R7", W(("wylacza_pod_obciazeniem", true), ("glosne_wentylatory", true)),
                "przegrzanie"),
            Diagnoza("R8", W(("przegrzanie", true)),
                "Przegrzewanie się komputera",
                "Wyczyść kurz z radiatorów i wentylatorów, wymień pastę termoprzewodzącą."),
            Diagnoza("R9", W(("wylacza_pod_obciazeniem", true), ("glosne_wentylatory", false)),
                "Zbyt słaby lub uszkodzony zasilacz albo wadliwy RAM",
                "Sprawdź moc zasilacza względem podzespołów i wykonaj test pamięci (MemTest86)."),

            // --- niebieski ekran ---
            Diagnoza("R10", W(("niebieski_ekran", true), ("po_aktualizacji", true)),
                "Niekompatybilny sterownik lub błędna aktualizacja",
                "Wycofaj sterownik lub aktualizację (Przywracanie systemu)."),
            Diagnoza("R11", W(("niebieski_ekran", true), ("po_aktualizacji", false)),
                "Uszkodzona pamięć RAM lub dysk",
                "Uruchom test pamięci oraz sprawdź dysk (CrystalDiskInfo, chkdsk)."),

            // --- wolne działanie ---
            Diagnoza("R12", W(("system_wolny", true), ("dysk_klika", true)),
                "Uszkodzony dysk twardy (HDD)",
                "Natychmiast wykonaj kopię zapasową danych i wymień dysk, najlepiej na SSD."),
            Diagnoza("R13", W(("system_wolny", true), ("dysk_klika", false), ("dysk_pelny", true)),
                "Przepełniony dysk systemowy",
                "Zwolnij miejsce: usuń zbędne pliki, uruchom Oczyszczanie dysku."),
            Diagnoza("R14", W(("system_wolny", true), ("dysk_klika", false), ("dysk_pelny", false), ("ram_zajety", true)),
                "Zbyt mało pamięci RAM lub zbyt wiele uruchomionych programów",
                "Zamknij zbędne programy, wyłącz autostart lub dołóż pamięć RAM."),
            Diagnoza("R15", W(("system_wolny", true), ("dysk_klika", false), ("dysk_pelny", false), ("ram_zajety", false)),
                "Złośliwe oprogramowanie lub zbędne procesy w tle",
                "Wykonaj pełne skanowanie antywirusowe i sprawdź programy w autostarcie."),

            // --- sieć ---
            Diagnoza("R16", W(("brak_internetu", true), ("inne_urzadzenia_maja_net", false)),
                "Awaria routera lub dostawcy internetu",
                "Zrestartuj router i modem, w razie potrzeby skontaktuj się z dostawcą."),
            Diagnoza("R17", W(("brak_internetu", true), ("inne_urzadzenia_maja_net", true), ("karta_sieciowa_widoczna", false)),
                "Problem ze sterownikiem lub uszkodzona karta sieciowa",
                "Zainstaluj ponownie sterownik karty sieciowej."),
            Diagnoza("R18", W(("brak_internetu", true), ("inne_urzadzenia_maja_net", true), ("karta_sieciowa_widoczna", true)),
                "Błędna konfiguracja adresu IP lub DNS",
                "Wykonaj w wierszu poleceń: ipconfig /release, ipconfig /renew, ipconfig /flushdns."),

            // --- dźwięk ---
            Diagnoza("R19", W(("brak_dzwieku", true), ("glosniki_wlaczone", false)),
                "Wyciszone lub wyłączone głośniki",
                "Włącz głośniki i sprawdź ustawienia głośności."),
            Diagnoza("R20", W(("brak_dzwieku", true), ("glosniki_wlaczone", true)),
                "Problem ze sterownikiem audio lub złym urządzeniem domyślnym",
                "Wybierz poprawne urządzenie odtwarzania i zainstaluj ponownie sterownik audio."),
        };
    }

    // Silnik wnioskowania
    public static class Silnik
    {
        private static bool Spelniona(Regula r, Dictionary<string, bool> fakty)
            => r.Jezeli.All(w => fakty.TryGetValue(w.Key, out bool v) && v == w.Value);

        private static bool Sprzeczna(Regula r, Dictionary<string, bool> fakty)
            => r.Jezeli.Any(w => fakty.TryGetValue(w.Key, out bool v) && v != w.Value);

        // odpowiedzi: lista par (fakt, TAK/NIE) w kolejności udzielania
        public static Wynik Wnioskuj(List<KeyValuePair<string, bool>> odpowiedzi)
        {
            var wynik = new Wynik();
            foreach (var o in odpowiedzi)
                wynik.Fakty[o.Key] = o.Value;

            // 1. Łańcuch w przód: odpalaj reguły, aż nic nowego się nie pojawi
            bool zmiana = true;
            while (zmiana)
            {
                zmiana = false;
                foreach (var r in BazaWiedzy.Reguly)
                {
                    if (wynik.Odpalone.Contains(r.Id) || !Spelniona(r, wynik.Fakty))
                        continue;

                    wynik.Odpalone.Add(r.Id);
                    if (r.JestDiagnoza) wynik.Diagnozy.Add(r);
                    else wynik.Fakty[r.To] = true;
                    zmiana = true;
                }
            }

            if (wynik.Diagnozy.Count > 0)
                return wynik;            // diagnoza postawiona - koniec

            // 2. Wybór następnego pytania: reguła z największą liczbą spełnionych warunków
            Regula? najlepsza = null;
            int najlepszaOcena = -1;
            string? pytanie = null;

            foreach (var r in BazaWiedzy.Reguly)
            {
                if (wynik.Odpalone.Contains(r.Id) || Sprzeczna(r, wynik.Fakty))
                    continue;

                var niewiadome = r.Jezeli.Keys
                    .Where(f => !wynik.Fakty.ContainsKey(f) && BazaWiedzy.Pytania.ContainsKey(f))
                    .ToList();
                if (niewiadome.Count == 0)
                    continue;

                int ocena = r.Jezeli.Count(w => wynik.Fakty.TryGetValue(w.Key, out bool v) && v == w.Value);
                if (ocena > najlepszaOcena)
                {
                    najlepsza = r;
                    najlepszaOcena = ocena;
                    pytanie = niewiadome[0];
                }
            }

            if (najlepsza != null)
            {
                wynik.NastepnePytanie = pytanie;
                wynik.Dlaczego = $"Pytam o to, ponieważ sprawdzam regułę {najlepsza.Id}: " +
                                 $"„{Opisz(najlepsza)}”. " +
                                 $"Spełnione warunki: {najlepszaOcena} z {najlepsza.Jezeli.Count}.";
            }
            return wynik;
        }

        // Zapis reguły w postaci czytelnej dla człowieka
        public static string Opisz(Regula r)
        {
            var warunki = r.Jezeli.Select(w => $"{w.Key.Replace('_', ' ')} = {(w.Value ? "TAK" : "NIE")}");
            return $"JEŻELI {string.Join(" ORAZ ", warunki)} TO {r.To}";
        }

        // Uzasadnienie: lista odpalonych reguł
        public static string Wyjasnij(Wynik wynik)
        {
            if (wynik.Odpalone.Count == 0)
                return "Żadna reguła nie została jeszcze uruchomiona.";
            var linie = wynik.Odpalone.Select(id =>
                $"{id}: {Opisz(BazaWiedzy.Reguly.First(r => r.Id == id))}");
            return string.Join(Environment.NewLine, linie);
        }
    }
}
