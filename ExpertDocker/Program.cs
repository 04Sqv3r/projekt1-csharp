using SystemEkspertowy;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("""
<!doctype html>
<html lang="pl">
<body style="font-family:sans-serif;max-width:650px;margin:40px auto;">
  <h2>Diagnostyka usterek komputera</h2>
  <p id="q">Ładowanie...</p>
  <button onclick="ans(true)">TAK</button>
  <button onclick="ans(false)">NIE</button>
  <button onclick="reset()">Od nowa</button>
  <pre id="out" style="background:#f4f4f4;padding:12px;margin-top:20px;"></pre>
  <script>
    let hist = [], cur = null;
    async function step() {
      const r = await fetch('/step', {
        method: 'POST',
        headers: {'Content-Type':'application/json'},
        body: JSON.stringify(hist)
      });
      cur = await r.json();
      if (cur.diagnozy.length) {
        document.getElementById('q').innerText = 'Diagnoza: ' + cur.diagnozy.map(d => d.to).join('; ');
        document.getElementById('out').innerText = 'Zalecenie: ' + cur.diagnozy.map(d => d.zalecenie).join('\n') + '\n\n' + cur.uzasadnienie;
      } else if (cur.nastepnePytanie) {
        document.getElementById('q').innerText = cur.trescPytania;
        document.getElementById('out').innerText = JSON.stringify(hist, null, 2);
      } else {
        document.getElementById('q').innerText = 'Brak diagnozy';
      }
    }
    function ans(v) { if (cur?.nastepnePytanie) { hist.push({klucz: cur.nastepnePytanie, wartosc: v}); step(); } }
    function reset() { hist = []; step(); }
    step();
  </script>
</body>
</html>
""", "text/html"));

app.MapPost("/step", (List<Odp> hist) =>
{
    var list = hist.Select(x => new KeyValuePair<string, bool>(x.Klucz, x.Wartosc)).ToList();
    var w = Silnik.Wnioskuj(list);
    return Results.Ok(new
    {
        nastepnePytanie = w.NastepnePytanie,
        trescPytania = w.NastepnePytanie != null ? BazaWiedzy.Pytania[w.NastepnePytanie] : null,
        diagnozy = w.Diagnozy.Select(d => new { d.To, d.Zalecenie }),
        uzasadnienie = Silnik.Wyjasnij(w)
    });
});

app.Run();
record Odp(string Klucz, bool Wartosc);