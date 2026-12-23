using System;

namespace TeknikServisTakip.DataAccess
{
    /// <summary>SQLite hatasını kullanıcının anlayacağı bir mesajla taşır.</summary>
    public class VeritabaniHatasi : Exception
    {
        public VeritabaniHatasi(string mesaj, Exception asilHata) : base(mesaj, asilHata)
        {
        }
    }
}
