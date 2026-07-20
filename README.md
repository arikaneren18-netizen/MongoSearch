# MongoSearch

MongoDB, Elasticsearch, ASP.NET Core ve Avalonia UI kullanılarak geliştirilmiş, yaklaşık 1 milyon ürün üzerinde hızlı arama yapabilen tam kapsamlı bir ürün arama sistemidir.

## Projenin Amacı

Bu projenin amacı, büyük miktardaki ürün verisini güvenli şekilde saklamak ve kullanıcıların ürün adı, marka, kategori ve açıklama alanlarında hızlı arama yapabilmesini sağlamaktır.

MongoDB ana veri deposu olarak kullanılmış, Elasticsearch ise gelişmiş ve hızlı metin araması için sisteme eklenmiştir.

## Sistem Mimarisi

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

## Kullanılan Teknolojiler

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

## Proje Yapısı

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

MongoDB bağlantısını ve ürün koleksiyonuna erişimi yönetir.

### MongoSearch.Seeder

Bogus kullanarak sahte ürün verileri oluşturur ve MongoDB'ye kaydeder.

### MongoSearch.Indexer

MongoDB'deki ürünleri Elasticsearch'e aktarır.

### MongoSearch.Elastic

Elasticsearch üzerinde arama yapan servis katmanını içerir.

### MongoSearch.Api

Masaüstü uygulamasından gelen arama isteklerini karşılayan REST API katmanıdır.

### MongoSearch.Desktop

Avalonia UI ile geliştirilmiş masaüstü kullanıcı arayüzüdür.

## Özellikler

- Yaklaşık 1 milyon ürün kaydı
- Bogus ile otomatik test verisi üretimi
- MongoDB üzerinde veri saklama
- Elasticsearch ile hızlı metin araması
- Ürün adı, marka, kategori ve açıklama alanlarında arama
- REST API desteği
- Sayfalama
- Modern koyu temalı masaüstü arayüzü
- Docker tabanlı servis yönetimi
- Katmanlı proje mimarisi

## Arama Endpoint'i

```http
GET /search?text=computer&page=1&pageSize=50
```

Örnek yerel adres:

```text
http://localhost:5157/search?text=computer&page=1&pageSize=50
```

## Elasticsearch Arama Alanları

Arama işlemi şu alanlarda yapılmaktadır:

- ProductName
- Brand
- Category
- Description

## Sayfalama

Sayfalama şu formülle hesaplanmaktadır:

```text
from = (page - 1) × pageSize
```

Örneğin:

```text
Sayfa 1 → 0. kayıttan başlar
Sayfa 2 → 50. kayıttan başlar
Sayfa 3 → 100. kayıttan başlar
```

## Projeyi Çalıştırma

Öncelikle Docker servislerini başlatın:

```bash
docker compose up -d
```

API projesini çalıştırın:

```bash
dotnet run --project MongoSearch.Api
```

Başka bir terminal açarak masaüstü uygulamasını çalıştırın:

```bash
dotnet run --project MongoSearch.Desktop
```

## Kullanılan Servis Adresleri

```text
MongoDB:        mongodb://localhost:27017
Elasticsearch:  http://localhost:9200
Kibana:         http://localhost:5601
Web API:        http://localhost:5157
```

## Elasticsearch Kayıt Sayısı

Kibana Dev Tools üzerinden aşağıdaki sorgu ile kontrol edilmiştir:

```http
GET products/_count
```

Sonuç:

```text
1.000.000 ürün
```

## Öğrenilen Konular

Bu proje kapsamında aşağıdaki konularda uygulamalı deneyim kazanılmıştır:

- Katmanlı mimari
- MongoDB
- Elasticsearch
- Bulk indexing
- Batch işlemleri
- Cursor kullanımı
- REST API geliştirme
- Asenkron programlama
- HttpClient
- JSON veri aktarımı
- Avalonia UI
- Data binding
- ReflectionBinding
- DataGrid
- Sayfalama
- Docker servisleri
- Git ve GitHub

## Geliştirici

Eren Arıkan

GitHub:  
https://github.com/arikaneren18-netizen