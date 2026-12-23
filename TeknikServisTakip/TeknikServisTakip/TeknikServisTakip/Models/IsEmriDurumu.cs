namespace TeknikServisTakip.Models
{
    public enum IsEmriDurumu
    {
        Bekliyor,
        Inceleniyor,
        ParcaBekliyor,
        Tamamlandi
    }

    public static class DurumMetni
    {
        // Sıralama yukarıdaki enum ile aynıdır; ComboBox'larda da bu dizi kullanılır.
        public static readonly string[] Hepsi =
        {
            "Bekliyor", "İnceleniyor", "Parça Bekliyor", "Tamamlandı"
        };

        public static string Getir(IsEmriDurumu durum)
        {
            return Hepsi[(int)durum];
        }
    }
}
