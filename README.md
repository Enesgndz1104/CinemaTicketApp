🇬🇧 English | 🇹🇷 [Türkçe](#turkce)

# CinemaTicketApp 🎬

A simple cinema ticket booking web application built with ASP.NET Core MVC.

## Features

- Browse the list of movies currently showing
- View movie details (title, description, duration, genre)
- Add new movies
- Buy a ticket for a movie (buyer name + seat number)
- View all sold tickets

## Tech Stack

- ASP.NET Core MVC (.NET 9)
- C#
- Bootstrap (Razor views)
- In-memory data store (no external database required)

## Getting Started

```bash
dotnet restore
dotnet run
```

The app starts on `http://localhost:5128` (or the port shown in the console) with `Movies/Index` as the home page.

> **Note:** data lives in memory and starts with three sample movies (Matrix, Inception, Interstellar). Movies and tickets you add are lost when the app restarts. Seat numbers are not checked for duplicates yet.

## Project Structure

```
Controllers/   MVC controllers (Home, Movies, Tickets)
Models/        Movie, Ticket, ErrorViewModel
Data/          In-memory static data store
Views/         Razor views
```

## Roadmap

- Persist data with Entity Framework Core and a real database
- Prevent selling the same seat twice for a movie

## License

MIT

---

<a id="turkce"></a>

# 🇹🇷 Türkçe — CinemaTicketApp 🎬

ASP.NET Core MVC ile geliştirilmiş basit bir sinema bileti satış web uygulaması.

## Özellikler

- Vizyondaki filmleri listeleme
- Film detaylarını görüntüleme (ad, açıklama, süre, tür)
- Yeni film ekleme
- Film için bilet alma (alıcı adı + koltuk numarası)
- Satılan tüm biletleri görüntüleme

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 9)
- C#
- Bootstrap (Razor görünümleri)
- Bellekte (in-memory) veri saklama; harici veritabanı gerekmez

## Kurulum

```bash
dotnet restore
dotnet run
```

Uygulama `http://localhost:5128` adresinde (veya konsolda görünen portta) açılır; ana sayfa `Movies/Index`'tir.

> **Not:** Veriler bellekte tutulur ve üç örnek filmle başlar (Matrix, Inception, Interstellar). Eklediğiniz film ve biletler uygulama yeniden başlayınca silinir. Aynı koltuğun iki kez satılması henüz engellenmiyor.

## Proje Yapısı

```
Controllers/   MVC controller'ları (Home, Movies, Tickets)
Models/        Movie, Ticket, ErrorViewModel
Data/          Bellekte çalışan statik veri deposu
Views/         Razor görünümleri
```

## Yol Haritası

- Verileri Entity Framework Core ve gerçek bir veritabanı ile kalıcı hale getirmek
- Bir filmde aynı koltuğun iki kez satılmasını engellemek

## Lisans

MIT
