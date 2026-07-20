# MongoSearch

MongoDB, Elasticsearch, ASP.NET Core ve Avalonia UI kullanılarak geliştirilmiş, yaklaşık **1 milyon ürün** üzerinde hızlı arama yapabilen tam kapsamlı bir ürün arama sistemidir.

---

# Projenin Amacı

Bu projenin amacı, büyük miktardaki ürün verisini güvenli şekilde saklamak ve kullanıcıların ürün adı, marka, kategori ve açıklama alanlarında hızlı arama yapabilmesini sağlamaktır.

MongoDB ana veri deposu olarak kullanılmış, Elasticsearch ise yüksek performanslı metin araması için sisteme entegre edilmiştir.

---

# Sistem Mimarisi

```text
Bogus
  ↓
MongoSearch.Seeder
  ↓
MongoDB
  ↓
MongoSearch.Indexer
  ↓
Elasticsearch
  ↓
MongoSearch.Api
  ↓
MongoSearch.Desktop
```

---

# Kullanılan Teknolojiler

- C#
- .NET
- MongoDB
- Elasticsearch
- Kibana
- Docker
- ASP.NET Core Minimal API
- Avalonia UI
- Bogus
- HttpClient
- DataGrid
- Git
- GitHub

---

# Proje Yapısı

```text
MongoSearch.Models
MongoSearch.Data
MongoSearch.Seeder
MongoSearch.Indexer
MongoSearch.Elastic
MongoSearch.Api
MongoSearch.Desktop
```

### MongoSearch.Models

Ürün modelini ve ortak veri yapılarını içerir.

### MongoSearch.Data

MongoDB bağlantısını ve veri erişimini yönetir.

### MongoSearch.Seeder

Bogus kullanarak yaklaşık 1 milyon sahte ürün üretir ve MongoDB'ye kaydeder.

### MongoSearch.Indexer

MongoDB'deki ürünleri Elasticsearch indeksine aktarır.

### MongoSearch.Elastic

Elasticsearch sorgularını gerçekleştiren servis katmanıdır.

### MongoSearch.Api

Desktop uygulamasından gelen istekleri karşılayan REST API katmanıdır.

### MongoSearch.Desktop

Avalonia UI kullanılarak geliştirilen masaüstü kullanıcı arayüzüdür.

---

# Özellikler

- Yaklaşık 1 milyon ürün kaydı
- Bogus ile otomatik veri üretimi
- MongoDB veri tabanı
- Elasticsearch tam metin araması
- Ürün adı, marka, kategori ve açıklama alanlarında arama
- REST API
- Sayfalama desteği
- Modern koyu tema
- Docker desteği
- Katmanlı mimari

---

# 📷 Uygulama Görüntüleri

## Ana Ekran

![Ana Ekran](screenshots/home.jpeg)

---

## "computer" Arama Sonucu

![Arama Sonucu](screenshots/search-computer.jpeg)

---

## Sayfalama

![Sayfalama](screenshots/pagination.jpeg)

---

# Arama Endpoint'i

```http
GET /search?text=computer&page=1&pageSize=50
```

Yerel adres:

```text
http://localhost:5157/search?text=computer&page=1&pageSize=50
```

---

# Elasticsearch Arama Alanları

Arama aşağıdaki alanlarda yapılmaktadır.

- ProductName
- Brand
- Category
- Description

---

# Sayfalama

```text
from = (page - 1) × pageSize
```

Örnek:

```text
Sayfa 1 → 0
Sayfa 2 → 50
Sayfa 3 → 100
```

---

# Projeyi Çalıştırma

Önce Docker servislerini başlatın.

```bash
docker compose up -d
```

API'yi çalıştırın.

```bash
dotnet run --project MongoSearch.Api
```

Desktop uygulamasını çalıştırın.

```bash
dotnet run --project MongoSearch.Desktop
```

---

# Servis Adresleri

```text
MongoDB        : mongodb://localhost:27017
Elasticsearch  : http://localhost:9200
Kibana         : http://localhost:5601
Web API        : http://localhost:5157
```

---

# Elasticsearch Kontrolü

Kibana Dev Tools üzerinden:

```http
GET products/_count
```

Sonuç:

```text
1.000.000 ürün
```

---

# Bu Projede Kazandığım Deneyimler

- Katmanlı mimari
- MongoDB
- Elasticsearch
- Bulk Indexing
- REST API geliştirme
- Minimal API
- Asenkron programlama
- HttpClient kullanımı
- JSON veri aktarımı
- Avalonia UI
- DataGrid
- Reflection Binding
- Sayfalama
- Docker
- Git
- GitHub

---

# Geliştirici

**Eren Arıkan**

Bilgisayar Mühendisliği Öğrencisi

GitHub:

https://github.com/arikaneren18-netizen
