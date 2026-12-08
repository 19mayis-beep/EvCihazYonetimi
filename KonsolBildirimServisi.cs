using System;

namespace EvCihazYonetimi
{
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[Bildirim] {mesaj}");
        }
    }
}
