# EvCihazYonetimi
NYP 1. hafta ödevi

## Hafta 2 Güncellemeleri

- **Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?**  
  Birinci haftada tüm cihazlar doğrudan `Cihaz` sınıfından oluşturuluyordu. 2. haftada bu sınıfı `abstract` yaptım ve bütün cihazlarda ortak olan `Kimlik`, `Ad`, `AcikMi` özellikleri ile açma/kapatma metotlarını burada tuttum. Her cihazın listelemede kendi bilgisini döndürebilmesi için de `BilgiGetir()` metodunu soyut olarak ekledim.

- **Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?**  
  Her cihazın kendine özel ayarları ve sınır kontrolleri olduğu için tek sınıfta toplamak yerine ayırmak gerekti. Lambada 1-100 arası parlaklık, klimada 16-30 °C arası sıcaklık ayarı varken güvenlik sisteminde böyle bir ayar bulunmuyor. Ayrı sınıflar sayesinde her cihaz kendi özelliğini ve geçerlilik kontrolünü kendi içinde tutuyor.

- **IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?**  
  Sadece lamba ve klimanın değeri ayarlanabiliyor; güvenlik sistemi ise yalnızca açılıp kapatılıyor. Ayarlanabilen cihazları ortak bir yapıda toplamak ve güvenlik sistemine yanlışlıkla ayar yapılmasını engellemek için `IAyarlanabilir` arayüzünü yalnızca lamba ve klima sınıflarına uyguladım.
