# SatisSayfasi
C# Windows Forms ve SQL Server kullanılarak geliştirilmiş satış otomasyonu.


SatisSayfasi – Satış Otomasyonu

C# Windows Forms ve Microsoft SQL Server kullanılarak geliştirilmiş masaüstü satış otomasyonu uygulaması.

- Proje Hakkında

SatisSayfasi, müşteri ve ürün bilgilerinin yönetilmesini, stok kontrolü yapılarak satış oluşturulmasını ve gerçekleştirilen satışların takip edilmesini sağlayan bir Windows Forms uygulamasıdır.

Proje, C# ile veritabanı işlemlerini, ADO.NET kullanımını, SQL sorgularını ve Stored Procedure mantığını uygulamalı olarak geliştirmek amacıyla hazırlanmıştır.

- Kullanılan Teknolojiler

Programlama Dili: C#

Platform: .NET Framework 3.5

Arayüz: Windows Forms

Veritabanı: Microsoft SQL Server

Veritabanı Erişimi: ADO.NET

Veri Gösterimi: DataTable ve DataGridView

SQL: T-SQL ve Stored Procedures

- Özellikler

Müşteri İşlemleri

Müşterilerin veritabanından listelenmesi.

Müşteri bilgilerinin ComboBox üzerinden seçilmesi.

Ürün ve Stok İşlemleri

Ürünlerin listelenmesi.

Ürün fiyatının görüntülenmesi.

Mevcut stok miktarının görüntülenmesi.

Satış öncesinde stok kontrolü yapılması.

Satış sonrasında stok miktarının güncellenmesi.

Satış İşlemleri

Müşteri ve ürün seçimi.

Satış miktarının belirlenmesi.

Toplam tutarın otomatik hesaplanması.

Geçersiz miktar girişlerinin kontrol edilmesi.

Yetersiz stok durumunun kontrol edilmesi.

Stored Procedure aracılığıyla sipariş oluşturulması.

Satış sonrasında ekranın temizlenmesi.

Satış Geçmişi

Gerçekleşen satışların listelenmesi.

Sipariş numarasının görüntülenmesi.

Müşteri ve ürün bilgilerinin görüntülenmesi.

Satış miktarı ve tutarının görüntülenmesi.

Satış tarihinin görüntülenmesi.

Başlangıç ve bitiş tarihine göre filtreleme.

🗄️ Veritabanı Yapısı

Proje içerisinde kullanılan temel tablolar:

Tablo

Açıklama

Customers

Müşteri bilgileri

Products

Ürün ve stok bilgileri

Orders

Sipariş kayıtları

OrderDetails

Sipariş detayları

StockMovements

Stok hareketleri

Sipariş oluşturma işlemi için kullanılan Stored Procedure:

dbo.sp_CreateOrder

- Kurulum

Projeyi GitHub üzerinden bilgisayarınıza indirin veya klonlayın.

Visual Studio ile .sln dosyasını açın.

SQL Server üzerinde Lesson30SalesDB veritabanını oluşturun.

Gerekli tabloları ve dbo.sp_CreateOrder Stored Procedure nesnesini oluşturun.

App.config dosyasındaki bağlantı dizesini kendi SQL Server ortamınıza göre düzenleyin.

Projeyi Build → Rebuild Solution ile derleyin.

Uygulamayı çalıştırın.

Not: Veritabanı yedek dosyası veya oluşturma scriptleri depoda bulunmuyorsa veritabanını ayrıca hazırlamanız gerekir.

- Güvenlik

Gerçek veritabanı parolalarını GitHub üzerinde paylaşmayın.

Kişisel bağlantı bilgilerinizi depoya eklemeyin.

Hassas yapılandırma bilgilerini herkese açık hale getirmeyin.

- Projenin Amacı

Bu proje ile aşağıdaki konularda pratik deneyim kazanılması hedeflenmiştir:

C# Windows Forms geliştirme

ADO.NET ile SQL Server bağlantısı

Parametreli SQL sorguları

Stored Procedure kullanımı

DataTable ve DataGridView kullanımı

Stok ve sipariş yönetimi

Hata yönetimi

Veritabanı işlemlerinin masaüstü uygulamasına entegrasyonu

Proje: SatisSayfasi
Geliştirme Teknolojisi: C# / .NET Framework 3.5 / SQL Server
