# Sınav Yönetim Sistemi

Lise yıllarında geliştirdiğim Sınav takvimi hazırlama uygulamasını bu zamanda AI araçları ile restore ettim. Bu proje, eğitim kurumlarının karmaşık sınav süreçlerini dijitalleştirmek, hatasız bir şekilde planlamak ve raporlamak amacıyla tasarlanmış kapsamlı bir masaüstü uygulamasıdır.

## Proje Hakkında

Sınav Yönetim Sistemi, özellikle liselerde yürütülen **Sorumluluk Sınavları** ve **Ortak Sınavlar** süreçlerinin yönetimini hedeflemektedir. Geleneksel yöntemlerle (kağıt-kalem veya Excel) yapılan planlamaların getirdiği zaman kaybını ve çakışma risklerini minimize etmek için geliştirilmiştir. Microsoft Access veritabanı altyapısı üzerinde çalışan sistem, öğrenci verilerinden sınav salonlarına kadar tüm süreci entegre bir şekilde yönetir.

## Özellikler ve Fonksiyonlar

Uygulama, okul yönetiminin ihtiyaç duyduğu temel fonksiyonları modüler bir yapıda sunmaktadır:

### 1. Sınav Planlama ve Takvimlendirme
*   **Dinamik Takvim Oluşturma:** Sınav tarihleri ve saatleri, çakışma kontrolleri yapılarak sisteme girilir.
*   **Dönem Yönetimi:** Farklı eğitim dönemleri için ayrı sınav takvimleri oluşturulabilir ve arşivlenebilir.

### 2. Ortak Sınav Modülü
*   **Kapsamlı Planlama:** Tüm okul genelinde eş zamanlı yapılan ortak sınavların organizasyonu.
*   **Oturma Düzeni:** Öğrencilerin sınav salonlarına (Kelebek Sistemi vb.) otomatik veya manuel dağıtımı.
*   **Gözetmen Atama:** Sınav salonlarına öğretmen atamalarının yapılması.

### 3. Sorumluluk Sınavı Yönetimi
*   **Ders Bazlı Tanımlama:** Hangi derslerden sorumluluk sınavı yapılacağının belirlenmesi.
*   **Öğrenci Eşleştirme:** Sorumlu öğrencilerin ilgili ders sınavlarına atanması.

### 4. Raporlama ve Çıktı Alma (PDF)
*   **Resmi Evrak Formatı:** Sınav programları, öğrenci imza listeleri, salon yoklama listeleri ve sonuç tutanakları tek tıkla PDF formatında üretilir.
*   **Toplu Çıktı:** Tüm sınav evraklarının topluca veya seçili olarak yazdırılabilmesi.

### 5. Veri ve Veritabanı Yönetimi
*   **Yedekleme ve Geri Yükleme:** `.mdb` (Access) dosyaları üzerinden veritabanı yedeği alma ve eski yedeği geri yükleme imkanı.
*   **Esnek Veri Girişi:** Öğrenci ve ders bilgilerinin kolayca eklenmesi ve güncellenmesi.

## Nasıl Çalışır?

Program başlatıldığında kullanıcıyı ana kontrol paneli karşılar. Bu panel üzerinden:
*   **Veri Girişi Butonları:** Öğrenci ve ders veritabanını güncellemek için kullanılır.
*   **Sınav Butonları:** İlgili döneme ait sınav planlama sihirbazını başlatır.
*   **PDF/Rapor Butonu:** Planlanan sınavların çıktılarını almak için raporlama ekranını açar.
*   **Yönetici Ayarları:** Okul müdürü bilgisi gibi parametrik değerlerin değiştirilmesini sağlar.

## Teknik Detaylar
*   **Dil:** C# (.NET Framework)
*   **Arayüz:** Windows Forms (WinForms)
*   **Veritabanı:** Microsoft Access (OleDB)
*   **Mimari:** Proje, sürdürülebilirlik ve geliştirilebilirlik açısından **SOLID** prensiplerine uygun olarak restore edilmiş, katmanlı mimari ve Dependency Injection yapıları entegre edilmiştir.

