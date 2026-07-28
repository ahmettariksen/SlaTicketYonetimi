# Destek Çözüm API - SLA ve Bilet Yönetim Sistemi

Bu proje, müşteri destek taleplerini (tickets) yönetmek, SLA (Hizmet Seviyesi Anlaşması) süreçlerini takip etmek ve otomatik arka plan görevleriyle ihlalleri denetlemek amacıyla geliştirilmiş katmanlı mimariye sahip bir .NET API projesidir.

---

## 🏗️ Mimari Yapı (Layered Architecture)

Proje, sorumlulukların ayrılması (Separation of Concerns) prensibine uygun olarak katmanlı bir yapıda tasarlanmıştır:

* **API.BusinessLayer (İş Katmanı):** İş kurallarının, servis mantığının ve doğrulamaların bulunduğu katmandır.
* **API.DataAccessLayer (Veri Erişim Katmanı):** Veritabanı operasyonlarının, Entity Framework Core yapılandırmalarının, DbContext ve Repository pattern (Unit of Work dahil) implementasyonlarının yer aldığı katmandır.
* **API (Sunum Katmanı / Background Services):** Controller'ların ve uygulamanın arka planında sürekli çalışan SLA İhlal Kontrol Servisi'nin (`BackgroundService`) barındığı katmandır.

---

## ⚙️ Öne Çıkan Özellikler

* **Otomatik SLA Takibi:** Arka planda çalışan bir `BackgroundService`, belirlenen periyotlarla biletlerin çözüm sürelerini tarar.
* **SLA İhlal Tespiti:** Süresi dolmuş ancak henüz kapatılmamış veya çözülmemiş biletleri otomatik olarak tespit ederek `SlaGeriDonus` durumunu günceller.
* **Otomatik Loglama / Geçmiş Kaydı:** SLA ihlali yaşayan biletler için sisteme otomatik olarak `TicketHistory` kaydı düşer.
* **Katmanlı Repository Deseni:** Veritabanı işlemlerinde esneklik ve sürdürülebilirlik sağlayan yapı.

---

## 🚀 Kurulum ve Çalıştırma

Projeyi yerel ortamınızda ayağa kaldırmak için şu adımları izleyebilirsiniz:

1. **Repoyu klonlayın:**
   ```bash
   git clone [https://github.com/ahmettariksen/SlaTicketYonetimi.git](https://github.com/ahmettariksen/SlaTicketYonetimi.git)