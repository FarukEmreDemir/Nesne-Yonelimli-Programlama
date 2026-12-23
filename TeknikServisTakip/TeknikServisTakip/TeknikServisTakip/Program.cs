using System;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;

namespace TeknikServisTakip
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Tablolar yoksa oluşturulur, varsa mevcut veriler korunur.
                Veritabani.Baslat();
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
                return;
            }

            Application.Run(new FrmAna());
        }
    }
}
