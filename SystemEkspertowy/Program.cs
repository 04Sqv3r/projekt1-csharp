// System ekspertowy: diagnostyka usterek komputera
// Punkt startowy programu.

using System.Windows.Forms;

namespace SystemEkspertowy
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new OknoGlowne());
        }
    }
}
