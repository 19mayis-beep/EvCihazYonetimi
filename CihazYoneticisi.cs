using System;
using System.Collections.Generic;

namespace EvCihazYonetimi
{
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar;
        private readonly IBildirimServisi bildirimServisi;
        private readonly DosyaKayitServisi dosyaKayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
        {
            if (bildirimServisi == null)
                throw new ArgumentNullException("bildirimServisi");
            if (dosyaKayitServisi == null)
                throw new ArgumentNullException("dosyaKayitServisi");

            this.bildirimServisi = bildirimServisi;
            this.dosyaKayitServisi = dosyaKayitServisi;
            this.cihazlar = new List<Cihaz>();
        }

        public void CihazEkle(int kimlik, string tur, string ad)
        {
            if (kimlik <= 0)
            {
                Console.WriteLine("Kimlik numarası pozitif bir sayı olmalıdır.");
                return;
            }

            if (CihazBul(kimlik) != null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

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
                yeniCihaz = new Lamba(kimlik, ad);
            else if (tur == "2")
                yeniCihaz = new Klima(kimlik, ad);
            else if (tur == "3")
                yeniCihaz = new GuvenlikSistemi(kimlik, ad);

            cihazlar.Add(yeniCihaz);

            string mesaj = $"{yeniCihaz.Ad} eklendi (Kimlik: {yeniCihaz.Kimlik}).";
            bildirimServisi.BildirimGonder(mesaj);
            dosyaKayitServisi.Kaydet($"Cihaz eklendi: [{yeniCihaz.Kimlik}] {yeniCihaz.Ad}");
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
            dosyaKayitServisi.Kaydet($"Cihaz açıldı: [{c.Kimlik}] {c.Ad}");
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
            dosyaKayitServisi.Kaydet($"Cihaz kapatıldı: [{c.Kimlik}] {c.Ad}");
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
            {
                bildirimServisi.BildirimGonder($"{c.Ad} parlaklığı %{deger} olarak ayarlandı.");
                dosyaKayitServisi.Kaydet($"Cihaz ayarlandı: [{c.Kimlik}] {c.Ad} -> Parlaklık %{deger}");
            }
            else if (c is Klima)
            {
                bildirimServisi.BildirimGonder($"{c.Ad} {deger} dereceye ayarlandı.");
                dosyaKayitServisi.Kaydet($"Cihaz ayarlandı: [{c.Kimlik}] {c.Ad} -> Sıcaklık {deger} °C");
            }
        }

        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (senaryo == null)
                return;

            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Senaryo çalıştırmak için önce sisteme cihaz eklemelisiniz.");
                return;
            }

            senaryo.Calistir(cihazlar);
            bildirimServisi.BildirimGonder($"{senaryo.Ad} senaryosu çalıştırıldı.");
            dosyaKayitServisi.Kaydet($"Senaryo çalıştırıldı: {senaryo.Ad}");
        }

        public void IslemGecmisiniGoster()
        {
            dosyaKayitServisi.GecmisiGoster();
        }
    }
}
