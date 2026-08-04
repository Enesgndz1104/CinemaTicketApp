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

## Project Structure

```
Controllers/   MVC controllers (Home, Movies, Tickets)
Models/        Movie, Ticket, ErrorViewModel
Data/          In-memory static data store
Views/         Razor views
```

## License

MIT
