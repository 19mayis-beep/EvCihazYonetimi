namespace EvCihazYonetimi
{
    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int parlaklik;

        public int Parlaklik
        {
            get { return parlaklik; }
            set
            {
                if (value >= 1 && value <= 100)
                {
                    parlaklik = value;
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            parlaklik = 50;
        }

        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
            {
                return false;
            }

            Parlaklik = deger;
            return true;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Kimlik}] {Ad} (Lamba) - Durum: {durum} - Parlaklık: %{Parlaklik}";
        }
    }
}
