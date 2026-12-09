// Test silnika: losowe sesje + dwa scenariusze kontrolne.
using SystemEkspertowy;

var los = new Random(1);
var osiagniete = new HashSet<string>();
int bezDiagnozy = 0, maxPytan = 0;

for (int i = 0; i < 5000; i++)
{
    var odp = new List<KeyValuePair<string, bool>>();
    Wynik w;
    while (true)
    {
        w = Silnik.Wnioskuj(odp);
        if (w.Diagnozy.Count > 0 || w.NastepnePytanie == null) break;
        odp.Add(new(w.NastepnePytanie, los.Next(2) == 0));
        if (odp.Count > 50) { Console.WriteLine("BŁĄD: pętla"); return 1; }
    }
    maxPytan = Math.Max(maxPytan, odp.Count);
    if (w.Diagnozy.Count > 0) foreach (var d in w.Diagnozy) osiagniete.Add(d.Id);
    else bezDiagnozy++;
}

var wszystkie = BazaWiedzy.Reguly.Where(r => r.JestDiagnoza).Select(r => r.Id).ToList();
var brakujace = wszystkie.Except(osiagniete).ToList();
Console.WriteLine($"Osiągnięte diagnozy: {wszystkie.Count - brakujace.Count} z {wszystkie.Count}");
Console.WriteLine($"Sesje bez diagnozy: {bezDiagnozy}, max pytań: {maxPytan}");

// scenariusz 1: nic się nie dzieje, kabel OK -> R2
static string Scenariusz(Dictionary<string, bool> odpowiedzi, out int pytan)
{
    var odp = new List<KeyValuePair<string, bool>>();
    Wynik w;
    while (true)
    {
        w = Silnik.Wnioskuj(odp);
        if (w.Diagnozy.Count > 0 || w.NastepnePytanie == null) break;
        odp.Add(new(w.NastepnePytanie, odpowiedzi.GetValueOrDefault(w.NastepnePytanie, false)));
    }
    pytan = odp.Count;
    return string.Join(",", w.Diagnozy.Select(d => d.Id)) + " | " + string.Join(",", w.Odpalone);
}

string s1 = Scenariusz(new() { ["nic_sie_nie_dzieje"] = true, ["kabel_zasilania_ok"] = true }, out int p1);
string s2 = Scenariusz(new()
{
    ["wentylatory_kreca_sie"] = true, ["brak_obrazu"] = true,
    ["monitor_dziala_gdzie_indziej"] = true, ["sygnaly_dzwiekowe"] = true
}, out int p2);
Console.WriteLine($"Scenariusz 1: {s1} ({p1} pytań)");
Console.WriteLine($"Scenariusz 2: {s2} ({p2} pytań)");

bool ok = brakujace.Count == 0 && s1.StartsWith("R2 |") && s2.StartsWith("R5 | R3,R5");
Console.WriteLine(ok ? "TESTY: OK" : "TESTY: BŁĄD");
return ok ? 0 : 1;
