using System;

namespace EvCihazYonetimi
{
    class Program
    {
        static CihazYoneticisi yonetici;

        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            yonetici = new CihazYoneticisi(bildirimServisi);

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
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        CihazEkleMenusu();
                        break;
                    case "3":
                        CihazAcMenusu();
                        break;
                    case "4":
                        CihazKapatMenusu();
                        break;
                    case "5":
                        CihazAyarlaMenusu();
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

        static void CihazEkleMenusu()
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

            yonetici.CihazEkle(tur, ad);
        }

        static void CihazAcMenusu()
        {
            Console.Write("Açılacak cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Geçerli bir kimlik numarası girin.");
                return;
            }

            yonetici.CihazAc(kimlik);
        }

        static void CihazKapatMenusu()
        {
            Console.Write("Kapatılacak cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Geçerli bir kimlik numarası girin.");
                return;
            }

            yonetici.CihazKapat(kimlik);
        }

        static void CihazAyarlaMenusu()
        {
            Console.Write("Ayarlanacak cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Geçerli bir kimlik numarası girin.");
                return;
            }

            Cihaz c = yonetici.CihazBul(kimlik);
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

            if (c is Lamba)
                Console.Write("Yeni parlaklık değeri (1-100): ");
            else if (c is Klima)
                Console.Write("Yeni hedef sıcaklık (16-30 °C): ");

            int deger;
            if (!int.TryParse(Console.ReadLine(), out deger))
            {
                Console.WriteLine("Geçersiz giriş. Mevcut değer korundu.");
                return;
            }

            yonetici.CihazAyarla(kimlik, deger);
        }
    }
}
