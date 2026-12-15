using System.Collections.Generic;

namespace EvCihazYonetimi
{
    public class GeceSenaryosu : ISenaryo
    {
        public string Ad
        {
            get { return "Gece Senaryosu"; }
        }

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba)
                {
                    c.Kapat();
                }
                else if (c is Klima)
                {
                    c.Ac();
                    ((Klima)c).Ayarla(21);
                }
                else if (c is GuvenlikSistemi)
                {
                    c.Ac();
                }
            }
        }
    }
}
