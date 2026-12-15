using System.Collections.Generic;

namespace EvCihazYonetimi
{
    public interface ISenaryo
    {
        string Ad { get; }
        void Calistir(List<Cihaz> cihazlar);
    }
}
