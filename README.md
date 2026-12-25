 🎬 Cinema Reservation & Management System

A desktop cinema ticketing, hall, and operational management system developed using C# and Windows Forms architecture. The project enables both cinema-goers to complete ticket and reservation processes and administrative staff to manage movies, screenings, and hall operations through a centralized interface.

 📌 The Platform Includes

* 🎟 **Ticketing & Reservation:** Movie selection, screening schedules, and real-time seat booking through an interactive seat selection module (`rYapcs.cs`).
* 📋 **Reservation Tracking:** Detailed listing, querying, and status management for all booked tickets (`Rezervasyonlar.cs`).
* 🎞 **Movie & Screening Management:** Adding new movies to the catalog, updating movie details/posters, and managing active screening schedules (`FilmEkle.cs`).
* 👥 **User & Staff Management:** Customer registration and ticketing staff account administration (`KullaniciEkle.cs`, `Kayıt.cs`).
* 🔐 **Admin Control Panel:** Central control dashboard for monitoring hall occupancy, ticket sales, and system records (`Admin.cs`).

 💡 My Contribution

* 🎨 **Desktop UI Design:** Designed responsive and intuitive Windows Forms windows and interactive UI components.
* ⚙️ **Business Logic & Workflow:** Implemented seat allocation checks, duplicate booking prevention, and reservation lifecycle algorithms.
* 🗄️ **Data Flow & Configuration:** Managed consistent application state and data transfer across forms using `App.config` and structured data entities.
* 🧩 **Modular Architecture:** Structured admin workflows and customer operations into clean, decoupled modules.

🧠 What I Learned

* Applying Object-Oriented Programming (OOP) principles within desktop software architecture using C#.
* Handling event-driven programming and inter-form communication in Windows Forms.
* Analyzing and optimizing algorithms for seat matrix allocation and reservation states.
* Implementing robust CRUD operations and maintaining data consistency across workflows.

 🛠 Tech Stack

* **Language:** C#
* **Framework / UI:** .NET Framework & Windows Forms (WinForms)
* **IDE:** Visual Studio
* **Configuration:** XML / `App.config`
 🚀 Project Purpose

* Digitalize traditional box-office operations to reduce manual errors and customer wait times.
* Streamline seat allocation and reservation tracking through an organized data workflow.
* Practice algorithmic design and desktop application architecture on a practical real-world scenario.

## Kullanım

Visual Studio ile `Algoritma Analizi.sln` dosyasını açıp çalıştırın.

- **Yönetici:** Kullanıcı adına `Admin` yazıp en az 8 karakterlik bir şifre girin. İlk girişte yazdığınız şifre yönetici şifresi olur.
- **Müşteri:** "Kayıt Ol" ile hesap açın; film, salon ve seans seçip koltuk ayırın.

Kullanıcılar, filmler ve rezervasyonlar `%AppData%\SinemaRezervasyon\veri.xml` dosyasında saklanır. Şifreler düz metin değil, PBKDF2 hash olarak tutulur. Veriler tek bilgisayar içindir; birden çok gişe için ortak bir veritabanı gerekir.
