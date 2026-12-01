using System;
using System.Collections.Generic;

namespace EvCihazYonetimi
{
    class Program
    {
        static List<Cihaz> cihazlar = new List<Cihaz>();
        static int sonrakiKimlik = 1;

        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetimi ---");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele();
                        break;
                    case "2":
                        CihazEkle();
                        break;
                    case "3":
                        CihazAc();
                        break;
                    case "4":
                        CihazKapat();
                        break;
                    case "5":
                        CihazAyarla();
                        break;
                    case "0":
                        devam = false;
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim yaptınız.");
                        break;
                }
            }
        }

        static void CihazlariListele()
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

        static void CihazEkle()
        {
            Console.WriteLine("Cihaz türü seçin:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Tür: ");
            string tur = Console.ReadLine();

            if (tur != "1" && tur != "2" && tur != "3")
            {
                Console.WriteLine("Geçersiz cihaz türü.");
                return;
            }

            Console.Write("Cihaz adı: ");
            string ad = Console.ReadLine();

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
            Console.WriteLine($"Cihaz eklendi. Kimlik: {sonrakiKimlik}");
            sonrakiKimlik++;
        }

        static Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                    return c;
            }
            return null;
        }

        static void CihazAc()
        {
            Console.Write("Açılacak cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Geçerli bir kimlik numarası girin.");
                return;
            }

            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
                return;
            }

            c.Ac();
            Console.WriteLine($"{c.Ad} açıldı.");
        }

        static void CihazKapat()
        {
            Console.Write("Kapatılacak cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Geçerli bir kimlik numarası girin.");
                return;
            }

            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
                return;
            }

            c.Kapat();
            Console.WriteLine($"{c.Ad} kapatıldı.");
        }

        static void CihazAyarla()
        {
            Console.Write("Ayarlanacak cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Geçerli bir kimlik numarası girin.");
                return;
            }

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

            if (c is Lamba)
            {
                Console.Write("Yeni parlaklık değeri (1-100): ");
                int deger;
                if (!int.TryParse(Console.ReadLine(), out deger))
                {
                    Console.WriteLine("Geçersiz giriş. Mevcut parlaklık korundu.");
                    return;
                }

                if (ayarlanabilir.Ayarla(deger))
                    Console.WriteLine($"Parlaklık %{deger} olarak ayarlandı.");
                else
                    Console.WriteLine("Geçersiz parlaklık değeri! 1-100 arasında olmalıdır. Mevcut değer korundu.");
            }
            else if (c is Klima)
            {
                Console.Write("Yeni hedef sıcaklık (16-30 °C): ");
                int deger;
                if (!int.TryParse(Console.ReadLine(), out deger))
                {
                    Console.WriteLine("Geçersiz giriş. Mevcut sıcaklık korundu.");
                    return;
                }

                if (ayarlanabilir.Ayarla(deger))
                    Console.WriteLine($"Hedef sıcaklık {deger} °C olarak ayarlandı.");
                else
                    Console.WriteLine("Geçersiz sıcaklık değeri! 16-30 arasında olmalıdır. Mevcut değer korundu.");
            }
        }
    }
}
