<div align="center">

# 📦 Kargo Takip Sistemi

**Gönderini ekle, yola çıkar, teslim edilene kadar takip et.**

Nesne Tabanlı Programlama (Object-Oriented Programming) dersi projesi

<img src="belgeler/ana-pencere.png" alt="Ana pencere: gönderi listesi, arama ve durum süzgeci" width="800">

</div>

## 💡 Bu proje ne ile ilgili?

Bir kargo şirketinin gönderilerini takip eden masaüstü uygulamasıdır. Yurtiçi ve yurtdışı gönderiler eklenir,
her birine benzersiz bir takip numarası verilir, ücreti hesaplanır ve teslim edilene kadar durumu izlenir.

```mermaid
flowchart LR
    A["📝 Gönderi eklenir<br/>takip numarası verilir"] --> B["📦 Hazırlanıyor"]
    B --> C["🚚 Yolda"]
    C --> D["✅ Teslim Edildi"]
```

## ✨ Neler yapabiliyor?

- **Gönderi ekleme:** yurtiçi için il ve ilçe, yurtdışı için ülke ve gümrük kodu alır; ücreti kendisi hesaplar.
- **Durum güncelleme:** gönderiyi sıradaki adıma geçirir. Adım atlanamaz, teslim edilen gönderi geri alınamaz.
- **Gönderi sorgulama:** takip numarasıyla ayrıntıyı ve aynı müşterinin diğer gönderilerini gösterir.
- **Müşteri tanıma:** müşteri telefonuyla tanınır, aynı adı taşıyan iki kişi karışmaz.
- **Arama ve süzme:** takip numarası, müşteri, alıcı, varış yeri veya duruma göre.
- **Kaydetme:** gönderiler dosyaya yazılır, program kapanınca kaybolmaz.

<table align="center">
<tr>
<th>Gönderi ekleme</th>
<th>Gönderi sorgulama</th>
</tr>
<tr>
<td><img src="belgeler/gonderi-ekle.png" alt="Gönderi ekleme penceresi: gönderen, telefon, alıcı, varış yeri ve ağırlık alanları" width="380"></td>
<td><img src="belgeler/gonderi-sorgula.png" alt="Sorgulama penceresi: gönderinin adımları ve ayrıntıları" width="420"></td>
</tr>
</table>

## 🧠 Nesne tabanlı programlama (OOP) ilkeleri

```mermaid
classDiagram
    class ITakipEdilebilir {
        <<interface>>
        +TakipNumarasi
        +Durum
        +DurumGuncelle(yeniDurum)
        +TakipBilgisi()
    }
    class Gonderi {
        <<abstract>>
        +Tur*
        +Varis*
        #KiloUcreti*
        +TeslimatUcreti()
    }
    class YurticiKargo {
        +Il
        +Ilce
    }
    class YurtdisiKargo {
        +Ulke
        +GumrukKodu
    }
    class Musteri {
        +Numara
        +Ad
        +Telefon
    }
    class KargoYonetici {
        +YurticiEkle()
        +YurtdisiEkle()
        +Bul(takipNumarasi)
    }
    class KargoDeposu {
        +Kaydet()
        +Yukle()
    }
    ITakipEdilebilir <|.. Gonderi
    Gonderi <|-- YurticiKargo
    Gonderi <|-- YurtdisiKargo
    Gonderi --> Musteri : göndereni
    KargoYonetici o-- Gonderi : yönetir
    KargoDeposu ..> KargoYonetici : kaydeder
```

| İlke | Anlamı | Projedeki yeri |
|---|---|---|
| **Kalıtım** (Inheritance) | Ortak özellikler tek sınıfta yazılır, diğerleri ondan türer | `YurticiKargo` ve `YurtdisiKargo`, `Gonderi` sınıfından türer |
| **Soyutlama** (Abstraction) | Ne yapılacağı belirlenir, ayrıntı alt sınıfa bırakılır | `ITakipEdilebilir` arayüzü (interface) ve soyut (abstract) `Gonderi` sınıfı |
| **Çok biçimlilik** (Polymorphism) | Aynı çağrı, nesnenin türüne göre farklı sonuç verir | `TeslimatUcreti()` yurtiçinde kilo başına 20, yurtdışında 50 lira hesaplar |
| **Kapsülleme** (Encapsulation) | Veri dışarıdan rastgele değiştirilemez | `Durum` yalnızca `DurumGuncelle()` ile değişir, gönderi listesi dışarıya salt okunur verilir |

Liste, gönderinin türünü bilmeden hepsine aynı şekilde davranır:

```csharp
foreach (Gonderi g in yonetici.Gonderiler)
    Console.WriteLine(g.Tur + ": " + g.TeslimatUcreti());   // her tür kendi ücretini hesaplar
```

Yeni bir kargo türü `Gonderi` sınıfından türetilir; liste, arama ve ücret kodu değişmez.
Yalnızca kaydetme sınıfına ve ekleme penceresine o türe özel alanlar eklenir.

## 🚀 Çalıştırma

1. Projeyi indirip **`KargoTakip.sln`** dosyasını Visual Studio ile aç.
2. **F5** tuşuna bas.

Windows ve .NET Framework 4.7.2 gerekir. İlk açılışta örnek gönderiler görünür.
Kayıtlar `%AppData%\KargoTakip\kargolar.xml` dosyasında tutulur; dosyayı silersen örnek gönderilerle yeniden başlar.

**Testler:** `KargoTakip.Testler` projesine sağ tıklayıp *Başlangıç Projesi Olarak Ayarla* de ve **Ctrl + F5** ile çalıştır. Kuralları sınayan 23 test vardır.

## 📁 Klasörler

| Klasör | İçerik |
|---|---|
| `KargoTakip/Modeller` | Gönderi, müşteri ve durum sınıfları |
| `KargoTakip/Servisler` | Gönderi yönetimi, dosyaya kaydetme, ağırlık okuma |
| `KargoTakip/Formlar` | Pencereler ve ortak görünüm |
| `KargoTakip.Testler` | Testler |

## ⚠️ Projenin sınırlılıkları

- Tek bilgisayarda ve tek kullanıcıyla çalışır; ağ üzerinden paylaşım ve kullanıcı girişi yoktur.
- Gönderi silme ve bilgilerini düzenleme yoktur.
- Ücretler örnektir. Başlangıçtaki kişiler ve gönderiler kurgusaldır.

---

<div align="center">

**Kübra Tüten**

Fırat Üniversitesi, Bilgisayar Mühendisliği
<br>
Nesne Tabanlı Programlama dersi projesi, 2025

</div>
