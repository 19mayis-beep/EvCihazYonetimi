using System.Collections.Generic;

namespace EvCihazYonetimi
{
    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad
        {
            get { return "Evden Çıkış"; }
        }

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba || c is Klima)
                {
                    c.Kapat();
                }
                else if (c is GuvenlikSistemi)
                {
                    c.Ac();
                }
            }
        }
    }
}
