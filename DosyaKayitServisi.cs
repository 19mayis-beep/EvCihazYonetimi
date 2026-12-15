using System;
using System.IO;
using System.Text;

namespace EvCihazYonetimi
{
    public class DosyaKayitServisi
    {
        private readonly string dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            this.dosyaYolu = dosyaYolu;
        }

        public void Kaydet(string islem)
        {
            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {islem}{Environment.NewLine}";
            File.AppendAllText(dosyaYolu, satir, Encoding.UTF8);
        }

        public void GecmisiGoster()
        {
            if (!File.Exists(dosyaYolu))
            {
                Console.WriteLine("Henüz işlem geçmişi kaydı bulunmamaktadır.");
                return;
            }

            string icerik = File.ReadAllText(dosyaYolu, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(icerik))
            {
                Console.WriteLine("Henüz işlem geçmişi kaydı bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- İşlem Geçmişi ---");
            Console.WriteLine(icerik);
        }
    }
}
