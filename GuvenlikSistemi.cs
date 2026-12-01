namespace EvCihazYonetimi
{
    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Kimlik}] {Ad} (Güvenlik Sistemi) - Durum: {durum}";
        }
    }
}
