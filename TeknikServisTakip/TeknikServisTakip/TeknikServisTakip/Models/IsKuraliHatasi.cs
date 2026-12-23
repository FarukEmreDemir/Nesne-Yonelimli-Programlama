using System;

namespace TeknikServisTakip.Models
{
    /// <summary>Bir doğrulama veya iş kuralı ihlal edildiğinde fırlatılır.</summary>
    public class IsKuraliHatasi : Exception
    {
        public IsKuraliHatasi(string mesaj) : base(mesaj)
        {
        }
    }
}
