using System;
using System.Windows.Forms;

namespace TeknikServisTakip.Forms
{
    /// <summary>Formların ortak mesaj kutuları.</summary>
    internal static class Mesaj
    {
        public static void Bilgi(string metin)
        {
            MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(string metin)
        {
            MessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Kural ihlali uyarı, veritabanı sorunu hata olarak gösterilir.
        public static void Goster(Exception hata)
        {
            if (hata is Models.IsKuraliHatasi)
                Uyari(hata.Message);
            else
                MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
