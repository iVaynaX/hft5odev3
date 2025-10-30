# Usta Platform — C# Örnek Projesi

Bu proje, bir **usta atama ve fiyat hesaplama sistemi** örneğidir.  
Amaç, gelen iş taleplerini uygun ustaya atamak, fiyatı dinamik kurallara göre hesaplamak ve günlük işleri planlamaktır.

---

## Projenin Amacı

Bu program, **Armut / UstaBurada** tarzı bir yapıyı küçük ölçekte simüle eder.

- Vatandaş bir iş talebi oluşturur.  
- Sistem uygun ustayı (`SimpleMatcher`) bulur.  
- İş emri (`WorkOrder`) oluşturulur.  
- Fiyat, aktif kurallara göre (`PricingEngine`) hesaplanır.  
- Günlük çizelgeye (`Schedule`) eklenir.  

---

## Kullanılan Temel Sınıflar

| Sınıf | Görevi |
|-------|---------|
| **Usta** | İş yapacak kişiyi temsil eder. |
| **Vatandas** | İş isteyen kişiyi temsil eder. |
| **Talep** | Vatandaşın iş isteğini tutar. |
| **WorkOrder** | Talep + Usta birleşimi, yani atanmış iş. |
| **Route** | Ustanın gideceği durakları içerir. |
| **SimpleMatcher** | Uygun ustayı seçen basit algoritma. |
| **Schedule** | Günlük iş listesini tutar. |
| **IPricingRule** | Fiyat kuralı arayüzü. |
| **PricingEngine** | Kuralları çalıştırarak fiyatı hesaplar. |
| **Guard / MoneyFormatter** | Yardımcı araçlar. |

---

## ⚙️ Kurulum Adımları

### 1️⃣ Gereksinimler
- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) veya üzeri  
- Visual Studio / Visual Studio Code  

---

### 2️⃣ Projeyi Çalıştırma

1. Yeni bir **Console App** oluştur:
   ```bash
   dotnet new console -n UstaPlatform
   cd UstaPlatform
   ```

2. Yukarıdaki kod dosyalarını (`Program.cs`, `Usta.cs`, `Talep.cs`, `WorkOrder.cs` vb.) projenin içine ekle.

3. Terminalden projeyi çalıştır:
   ```bash
   dotnet run
   ```

4. Konsolda şu tarz bir çıktı göreceksin 👇

   ```
   === Usta Platform Bilgi ===
   Usta: Ayşe
   Yapacağı İş: Tesisat
   Toplam Fiyat: 170 TL
   Rota Durakları:
   (0,0) -> (2,3) -> (4,5)
   Uygulanan Kurallar:
   - BaseFareRule (Temel ücret 100 TL)
   - WeekendSurchargeRule (Hafta sonu %20 ek ücret)
   - EmergencyFeeRule (Acil +50 TL)
   ```

---

## Fiyatlandırma Mantığı

Fiyatlar **kural tabanlı** şekilde belirlenir.  
Kurallar `IPricingRule` arayüzünü uygular.

| Kural Adı | Açıklama |
|------------|-----------|
| `BaseFareRule` | Temel ücret ekler. |
| `WeekendSurchargeRule` | Hafta sonu %20 fiyat artışı yapar. |
| `EmergencyFeeRule` | Talep acilse +50 TL ekler. |

Tüm kurallar `PricingEngine` içinde sırayla uygulanır.

---

## Örnek Akış

1. Vatandaş “Tesisat” işi ister.  
2. `SimpleMatcher` en uygun ustayı seçer (örnek: Ayşe).  
3. `WorkOrder` oluşturulur.  
4. `PricingEngine` fiyatı hesaplar.  
5. İş günlük plana (`Schedule`) eklenir.  
6. Rapor konsola yazdırılır.

---

## Route (Duraklar)

`Route` sınıfı, ustanın uğrayacağı noktaları saklar:
```csharp
wo.Rota = new Route { {0,0}, {2,3}, {4,5} };
```
ve yazdırıldığında:
```
(0,0) -> (2,3) -> (4,5)
```

## Lisans
Bu proje eğitim amaçlıdır. Serbestçe düzenleyebilir, paylaşabilir ve geliştirebilirsin.

-
