using System;

namespace WindowsFormsApp6
{
    public class Otomobil : Arac
    {
        public int KapiSayisi { get; set; }
        public string YakitTuru { get; set; }
        public string VitesTuru { get; set; }

        public Otomobil(
            string marka,
            string model,
            string renk,
            int uretimYili,
            decimal gunlukUcret,
            int kapiSayisi,
            string yakitTuru,
            string vitesTuru
        ) : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.KapiSayisi = kapiSayisi;
            this.YakitTuru = yakitTuru;
            this.VitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            if (gun <= 0)
                return 0m;

            return GunlukUcret * gun;
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} | {KapiSayisi} Kapı, {YakitTuru}, {VitesTuru}";
        }
    }
}