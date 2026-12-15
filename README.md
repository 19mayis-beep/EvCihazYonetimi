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


# Akıllı Ev Cihaz Yönetimi (Final Sürüm)

## Projenin Amacı
Bu proje, bir evdeki farklı akıllı cihazların (lamba, klima, güvenlik sistemi) konsol üzerinden yönetilmesini, toplu otomasyon senaryolarının çalıştırılmasını ve yapılan işlemlerin kalıcı olarak kayıt altına alınmasını sağlayan C# konsol uygulamasıdır.

## Temel Özellikler
- Farklı türde cihaz ekleme (benzersiz kimlik kontrolü ile) ve mevcut cihazları listeleme
- Cihazları açma, kapatma ve cihaz türüne göre parlaklık (%1-100) veya sıcaklık (16-30 °C) ayarlama
- Hazır otomasyon senaryoları (`Evden Çıkış` ve `Gece Senaryosu`) ile tek adımda toplu cihaz kontrolü
- Yapılan işlemlerde kullanıcıya anlık bildirim gösterme
- Önemli işlemleri `islem_gecmisi.txt` dosyasına kalıcı olarak kaydetme ve işlem geçmişini görüntüleme
- Hatalı kullanıcı girişlerinde programın çökmeden çalışmaya devam etmesi

## Kullanılan OOP Kavramları
- **Soyutlama (Abstraction):** Ortak cihaz yapısını tanımlamak için soyut `Cihaz` sınıfı; davranış sözleşmeleri için `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri kullanıldı.
- **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları ortak özellikleri `Cihaz` temel sınıfından devraldı.
- **Kapsülleme (Encapsulation):** Cihazların açık/kapalı durumu, parlaklık ve sıcaklık değerleri property ve metotlarla korunarak sınır dışı değer atamaları engellendi.
- **Çok Biçimlilik (Polymorphism):** `List<Cihaz>` üzerinden `BilgiGetir()` metodu her cihaz türüne göre farklı çıktı üretti; senaryolar da `ISenaryo` arayüzü üzerinden tek biçimde çalıştırıldı.

## Kullanılan SOLID Prensipleri
- **Single Responsibility (Tek Sorumluluk):** `Program` menü akışını, `CihazYoneticisi` cihaz operasyonlarını, `KonsolBildirimServisi` bildirimleri, `DosyaKayitServisi` dosya okuma/yazma işlerini, cihaz ve senaryo sınıfları ise yalnızca kendi kurallarını yönetir.
- **Open/Closed (Açık/Kapalı):** Sisteme yeni bir cihaz türü, yeni bir `ISenaryo` veya farklı bir `IBildirimServisi` eklendiğinde mevcut yönetici sınıfı değiştirilmeden sistem genişletilebilir.
- **Liskov Substitution (Liskov Yerine Geçme):** Alt cihaz sınıfları `Cihaz` yerine, senaryo sınıfları `ISenaryo` yerine sorunsuz şekilde kullanılabilir.
- **Interface Segregation (Arayüz Ayrımı):** Ayar yapma özelliği `IAyarlanabilir` olarak ayrıldığı için ayarlanamayan güvenlik sistemi gereksiz metotları uygulamak zorunda kalmaz.
- **Dependency Inversion (Bağımlılığın Tersine Çevrilmesi):** `CihazYoneticisi` somut sınıflara değil soyut `IBildirimServisi` ve `ISenaryo` arayüzlerine bağımlıdır.

## Programın Nasıl Çalıştırılacağı
1. Proje dosyalarını Visual Studio veya .NET uyumlu bir C# geliştirme ortamında açın (veya tüm `.cs` dosyalarını aynı `EvCihazYonetimi` ad alanı altında derleyin).
2. Uygulamayı başlattığınızda ekrana gelen menüden `1-7` arası seçeneklerle cihaz ekleyebilir, açıp kapatabilir, ayar yapabilir, senaryo çalıştırabilir ve işlem geçmişini görüntüleyebilirsiniz.
3. İşlem kayıtları programın çalıştığı dizindeki `islem_gecmisi.txt` dosyasında saklanır.

