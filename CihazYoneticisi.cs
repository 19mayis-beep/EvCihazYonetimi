using System;
using System.Collections.Generic;

namespace EvCihazYonetimi
{
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar;
        private readonly IBildirimServisi bildirimServisi;
        private int sonrakiKimlik;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            if (bildirimServisi == null)
                throw new ArgumentNullException("bildirimServisi");

            this.bildirimServisi = bildirimServisi;
            this.cihazlar = new List<Cihaz>();
            this.sonrakiKimlik = 1;
        }

        public void CihazEkle(string tur, string ad)
        {
            if (tur != "1" && tur != "2" && tur != "3")
            {
                Console.WriteLine("Geçersiz cihaz türü.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Cihaz adı boş olamaz.");
                return;
            }

            Cihaz yeniCihaz = null;

            if (tur == "1")
                yeniCihaz = new Lamba(sonrakiKimlik, ad);
            else if (tur == "2")
                yeniCihaz = new Klima(sonrakiKimlik, ad);
            else if (tur == "3")
                yeniCihaz = new GuvenlikSistemi(sonrakiKimlik, ad);

            cihazlar.Add(yeniCihaz);
            sonrakiKimlik++;

            bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} eklendi (Kimlik: {yeniCihaz.Kimlik}).");
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                    return c;
            }
            return null;
        }

        public void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz yok.");
                return;
            }

            foreach (Cihaz c in cihazlar)
            {
                Console.WriteLine(c.BilgiGetir());
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
                return;
            }

            c.Ac();
            bildirimServisi.BildirimGonder($"{c.Ad} açıldı.");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
                return;
            }

            c.Kapat();
            bildirimServisi.BildirimGonder($"{c.Ad} kapatıldı.");
        }

        public void CihazAyarla(int kimlik, int deger)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
                return;
            }

            if (!(c is IAyarlanabilir))
            {
                Console.WriteLine("Bu cihaz ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!c.AcikMi)
            {
                Console.WriteLine("Kapalı cihaz ayarlanamaz. Önce cihazı açmalısınız.");
                return;
            }

            IAyarlanabilir ayarlanabilir = (IAyarlanabilir)c;
            bool basarili = ayarlanabilir.Ayarla(deger);

            if (!basarili)
            {
                if (c is Lamba)
                    Console.WriteLine("Geçersiz parlaklık değeri! 1-100 arasında olmalıdır. Mevcut değer korundu.");
                else if (c is Klima)
                    Console.WriteLine("Geçersiz sıcaklık değeri! 16-30 arasında olmalıdır. Mevcut değer korundu.");

                return;
            }

            if (c is Lamba)
                bildirimServisi.BildirimGonder($"{c.Ad} parlaklığı %{deger} olarak ayarlandı.");
            else if (c is Klima)
                bildirimServisi.BildirimGonder($"{c.Ad} {deger} dereceye ayarlandı.");
        }
    }
}
