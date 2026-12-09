// System ekspertowy: diagnostyka usterek komputera
// Plik 2: interfejs użytkownika (Windows Forms), budowany w kodzie.

using System.Drawing;
using System.Windows.Forms;

namespace SystemEkspertowy
{
    public class OknoGlowne : Form
    {
        private static readonly Color Niebieski = Color.FromArgb(43, 95, 180);
        private static readonly Color Tlo = Color.FromArgb(244, 246, 250);

        // odpowiedzi użytkownika w kolejności udzielania
        private readonly List<KeyValuePair<string, bool>> odpowiedzi = new();
        private Wynik wynik = new Wynik();

        private readonly Label lblNumer = new Label();
        private readonly Label lblPytanie = new Label();
        private readonly Label lblDlaczego = new Label();
        private readonly Button btnTak = new Button();
        private readonly Button btnNie = new Button();
        private readonly Button btnCofnij = new Button();
        private readonly Button btnDlaczego = new Button();
        private readonly Button btnOdNowa = new Button();
        private readonly TextBox txtHistoria = new TextBox();
        private readonly Label lblDiagnoza = new Label();
        private readonly Label lblZalecenie = new Label();
        private readonly TextBox txtUzasadnienie = new TextBox();

        public OknoGlowne()
        {
            Text = "System ekspertowy – diagnostyka usterek komputera";
            ClientSize = new Size(780, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tlo;
            Font = new Font("Segoe UI", 10F);

            BudujInterfejs();
            OdNowa();
        }

        private void BudujInterfejs()
        {
            // --- nagłówek ---
            var naglowek = new Label
            {
                Text = "Diagnostyka usterek komputera",
                Location = new Point(0, 0),
                Size = new Size(780, 50),
                BackColor = Niebieski,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(naglowek);

            // --- ramka z pytaniem ---
            var gbPytanie = new GroupBox
            {
                Text = "Pytanie",
                Location = new Point(14, 62),
                Size = new Size(752, 200)
            };
            lblNumer.SetBounds(14, 22, 720, 18);
            lblNumer.ForeColor = Color.Gray;
            lblNumer.Font = new Font("Segoe UI", 9F);

            lblPytanie.SetBounds(14, 42, 720, 50);
            lblPytanie.Font = new Font("Segoe UI", 13F);

            Przycisk(btnTak, "TAK", 14, 100, 100);
            Przycisk(btnNie, "NIE", 122, 100, 100);
            Przycisk(btnCofnij, "Cofnij", 230, 100, 100);
            Przycisk(btnDlaczego, "Dlaczego pytasz?", 338, 100, 150);
            Przycisk(btnOdNowa, "Od nowa", 496, 100, 110);
            btnTak.ForeColor = Color.FromArgb(27, 110, 44);
            btnNie.ForeColor = Color.FromArgb(163, 33, 33);

            btnTak.Click += (s, e) => Odpowiedz(true);
            btnNie.Click += (s, e) => Odpowiedz(false);
            btnCofnij.Click += (s, e) => Cofnij();
            btnDlaczego.Click += (s, e) => lblDlaczego.Text = wynik.Dlaczego;
            btnOdNowa.Click += (s, e) => OdNowa();

            lblDlaczego.SetBounds(14, 146, 720, 46);
            lblDlaczego.ForeColor = Color.FromArgb(85, 85, 85);
            lblDlaczego.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);

            gbPytanie.Controls.AddRange(new Control[]
            {
                lblNumer, lblPytanie, btnTak, btnNie, btnCofnij, btnDlaczego, btnOdNowa, lblDlaczego
            });
            Controls.Add(gbPytanie);

            // --- ramka z historią odpowiedzi ---
            var gbHistoria = new GroupBox
            {
                Text = "Udzielone odpowiedzi",
                Location = new Point(14, 272),
                Size = new Size(752, 150)
            };
            txtHistoria.SetBounds(10, 22, 732, 118);
            txtHistoria.Multiline = true;
            txtHistoria.ReadOnly = true;
            txtHistoria.ScrollBars = ScrollBars.Vertical;
            txtHistoria.BackColor = Color.White;
            gbHistoria.Controls.Add(txtHistoria);
            Controls.Add(gbHistoria);

            // --- ramka z wynikiem ---
            var gbWynik = new GroupBox
            {
                Text = "Wynik diagnozy",
                Location = new Point(14, 432),
                Size = new Size(752, 256)
            };
            lblDiagnoza.SetBounds(10, 22, 732, 50);
            lblDiagnoza.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            lblZalecenie.SetBounds(10, 74, 732, 50);
            lblZalecenie.Font = new Font("Segoe UI", 11F);

            txtUzasadnienie.SetBounds(10, 128, 732, 118);
            txtUzasadnienie.Multiline = true;
            txtUzasadnienie.ReadOnly = true;
            txtUzasadnienie.ScrollBars = ScrollBars.Vertical;
            txtUzasadnienie.BackColor = Color.White;
            txtUzasadnienie.Font = new Font("Consolas", 9F);

            gbWynik.Controls.AddRange(new Control[] { lblDiagnoza, lblZalecenie, txtUzasadnienie });
            Controls.Add(gbWynik);
        }

        private static void Przycisk(Button b, string tekst, int x, int y, int szerokosc)
        {
            b.Text = tekst;
            b.SetBounds(x, y, szerokosc, 36);
            b.FlatStyle = FlatStyle.System;
        }

        // ---------------------------------------------------------- logika
        private void OdNowa()
        {
            odpowiedzi.Clear();
            Odswiez();
        }

        private void Odpowiedz(bool wartosc)
        {
            if (wynik.NastepnePytanie != null)
            {
                odpowiedzi.Add(new KeyValuePair<string, bool>(wynik.NastepnePytanie, wartosc));
                Odswiez();
            }
        }

        private void Cofnij()
        {
            if (odpowiedzi.Count > 0)
            {
                odpowiedzi.RemoveAt(odpowiedzi.Count - 1);
                Odswiez();
            }
        }

        // Przelicza wnioskowanie i aktualizuje cały ekran
        private void Odswiez()
        {
            wynik = Silnik.Wnioskuj(odpowiedzi);
            lblDlaczego.Text = "";

            // historia odpowiedzi
            var linie = new List<string>();
            for (int i = 0; i < odpowiedzi.Count; i++)
            {
                var o = odpowiedzi[i];
                linie.Add($"{i + 1}. {BazaWiedzy.Pytania[o.Key]}  →  {(o.Value ? "TAK" : "NIE")}");
            }
            txtHistoria.Text = linie.Count > 0
                ? string.Join(Environment.NewLine, linie)
                : "(brak odpowiedzi)";

            bool koniec = wynik.Diagnozy.Count > 0 || wynik.NastepnePytanie == null;
            btnTak.Enabled = !koniec;
            btnNie.Enabled = !koniec;
            btnDlaczego.Enabled = !koniec;
            btnCofnij.Enabled = odpowiedzi.Count > 0;

            if (!koniec)
            {
                lblNumer.Text = $"Pytanie {odpowiedzi.Count + 1}";
                lblPytanie.Text = BazaWiedzy.Pytania[wynik.NastepnePytanie!];
                lblDiagnoza.Text = "Konsultacja w toku…";
                lblDiagnoza.ForeColor = Color.Gray;
                lblZalecenie.Text = "";
                txtUzasadnienie.Text = "";
            }
            else if (wynik.Diagnozy.Count > 0)
            {
                lblNumer.Text = "Konsultacja zakończona";
                lblPytanie.Text = "Diagnoza została postawiona.";
                lblDiagnoza.Text = "Diagnoza: " + string.Join("; ", wynik.Diagnozy.Select(d => d.To));
                lblDiagnoza.ForeColor = Niebieski;
                lblZalecenie.Text = "Zalecenie: " + string.Join(" ", wynik.Diagnozy.Select(d => d.Zalecenie));
                txtUzasadnienie.Text = "Uzasadnienie (uruchomione reguły):" + Environment.NewLine
                                       + Silnik.Wyjasnij(wynik);
            }
            else
            {
                lblNumer.Text = "Konsultacja zakończona";
                lblPytanie.Text = "Nie udało się jednoznacznie zdiagnozować problemu.";
                lblDiagnoza.Text = "Brak diagnozy";
                lblDiagnoza.ForeColor = Color.FromArgb(163, 33, 33);
                lblZalecenie.Text = "Baza wiedzy nie zawiera reguły pasującej do podanych objawów. " +
                                    "Skontaktuj się z serwisem.";
                txtUzasadnienie.Text = Silnik.Wyjasnij(wynik);
            }
        }
    }
}
