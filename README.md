# EvCihazYonetimi
NYP 1. hafta ödevi

## Hafta 2 Güncellemeleri

- **Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?**  
  Birinci haftada tüm cihazlar doğrudan `Cihaz` sınıfından oluşturuluyordu. 2. haftada bu sınıfı `abstract` yaptım ve bütün cihazlarda ortak olan `Kimlik`, `Ad`, `AcikMi` özellikleri ile açma/kapatma metotlarını burada tuttum. Her cihazın listelemede kendi bilgisini döndürebilmesi için de `BilgiGetir()` metodunu soyut olarak ekledim.

- **Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?**  
  Her cihazın kendine özel ayarları ve sınır kontrolleri olduğu için tek sınıfta toplamak yerine ayırmak gerekti. Lambada 1-100 arası parlaklık, klimada 16-30 °C arası sıcaklık ayarı varken güvenlik sisteminde böyle bir ayar bulunmuyor. Ayrı sınıflar sayesinde her cihaz kendi özelliğini ve geçerlilik kontrolünü kendi içinde tutuyor.

- **IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?**  
  Sadece lamba ve klimanın değeri ayarlanabiliyor; güvenlik sistemi ise yalnızca açılıp kapatılıyor. Ayarlanabilen cihazları ortak bir yapıda toplamak ve güvenlik sistemine yanlışlıkla ayar yapılmasını engellemek için `IAyarlanabilir` arayüzünü yalnızca lamba ve klima sınıflarına uyguladım.


## Hafta 3 Güncellemeleri

- **CihazYoneticisi neden oluşturuldu?**  
  2. haftada cihaz listesi tutma, arama, açma, kapatma ve ayarlama işlerinin tamamı `Program.cs` içindeydi. Kodun büyümesiyle birlikte menü yönetimi ile cihaz yönetimi birbirine karışmaya başladı. Bu işlemleri ayırıp `Program` sınıfını sadece menüden sorumlu tutmak için `CihazYoneticisi` sınıfını oluşturdum.

- **CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?**  
  Bildirimlerin şimdilik konsola yazılması gerekiyor ama ileride SMS veya başka bir yöntem eklenebilir. Eğer doğrudan `KonsolBildirimServisi` kullanılsaydı, yeni bir bildirim yöntemi eklendiğinde `CihazYoneticisi` kodunu da değiştirmek gerekecekti. `IBildirimServisi` arayüzüne bağlanarak yönetici sınıfını somut bildirim sınıflarından bağımsız hale getirdim.

- **Bildirim servisi neden constructor üzerinden verilmektedir?**  
  `CihazYoneticisi` kendi içinde `new KonsolBildirimServisi()` oluşturursa yine tek bir sınıfa bağımlı kalır. Servisi constructor üzerinden dışarıdan vererek (Dependency Injection) hangi bildirim yönteminin kullanılacağına dışarıdan karar verebiliyoruz; böylece servisi değiştirirken `CihazYoneticisi` sınıfına hiç dokunmamış oluyoruz.

- **Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları:**  
  - **Single Responsibility (Tek Sorumluluk):** Her sınıf tek bir iş yapar. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirimi, cihaz sınıfları da kendi özelliklerini yönetir.
  - **Open/Closed (Açık/Kapalı):** Sisteme yeni bir cihaz türü veya `SmsBildirimServisi` gibi yeni bir bildirim sınıfı eklemek istediğimizde mevcut `CihazYoneticisi` kodunu değiştirmeden genişletebiliriz.
  - **Liskov Substitution (Liskov Yerine Geçme):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` yerine geçerek `List<Cihaz>` içinde sorunsuz şekilde çalışır.
  - **Interface Segregation (Arayüz Ayrımı):** Ayar özelliği `IAyarlanabilir` olarak ayrıldığı için güvenlik sistemi kullanmadığı metodu uygulamak zorunda kalmaz; `IBildirimServisi` de sadece tek bir bildirim metodunu içerir.
  - **Dependency Inversion (Bağımlılığın Tersine Çevrilmesi):** `CihazYoneticisi` somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağımlı tutulmuştur.
