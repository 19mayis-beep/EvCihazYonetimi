namespace EvCihazYonetimi
{
    public class Klima : Cihaz, IAyarlanabilir
    {
        private int hedefSicaklik;

        public int HedefSicaklik
        {
            get { return hedefSicaklik; }
            set
            {
                if (value >= 16 && value <= 30)
                {
                    hedefSicaklik = value;
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            hedefSicaklik = 24;
        }

        public bool Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                return false;
            }

            HedefSicaklik = deger;
            return true;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Kimlik}] {Ad} (Klima) - Durum: {durum} - Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }
}
