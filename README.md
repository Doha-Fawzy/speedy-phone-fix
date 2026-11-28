# Speedy Phone Fix — Mobile Repair & Service Platform

A full-stack bilingual (English / Swedish) web platform and admin management dashboard built with **ASP.NET Core (.NET 10.0)**, **Entity Framework Core**, and **Tailwind CSS** for mobile device repair services, bookings, pricing, product catalog, and customer reviews.

---

## Live Demo

- **Live Preview:** [https://speedyphonefix-preview.runasp.net](https://speedyphonefix-preview.runasp.net)

---

## Key Features

- **Bilingual Support:** Localized public interface supporting English (`en`) and Swedish (`sv`) via `.resx` resource files.
- **Repair & Service Catalog:** Structured repair categories, device models, repair options, and transparent pricing lists.
- **Online Repair Booking:** Customer booking workflow with interactive repair stepper and service selection.
- **Product Storefront & Reviews:** Product details pages, image galleries, and customer review management.
- **Admin Dashboard:** Dedicated management portal for services, repair items, categories, bookings, and media uploads.
- **Clean Layered Architecture:** Separated into `Domain`, `Application`, `Infrastructure`, and Web MVC/UI layers.

---

## Tech Stack

- **Backend:** C#, ASP.NET Core MVC (.NET 10.0), Entity Framework Core, SQL Server
- **Frontend:** Razor Views, Tailwind CSS, JavaScript
- **Security & Integrations:** Cookie/Role-based Admin Authentication, Google reCAPTCHA, OpenAI API integration

---

## Local Setup & Configuration

### 1. Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or Full Instance)
- Node.js & npm (optional, only if recompiling Tailwind CSS assets)

### 2. Configure `appsettings.json`
For security reasons, sensitive credentials and API keys are omitted from the repository. Before running the project, open `appsettings.json` (or create `appsettings.Development.json`) and update the placeholders with your own environment values:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=Your_Server_Here,1433;Database=Your_DB_Here;User Id=Your_Username_Here;Password=Your_Password_Here;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "OpenAI": {
    "ApiKey": "YOUR_OPENAI_API_KEY"
  },
  "ReCaptcha": {
    "SiteKey": "YOUR_RECAPTCHA_SITE_KEY",
    "SecretKey": "YOUR_RECAPTCHA_SECRET_KEY"
  }
}
```

### 3. Database Setup
You can initialize the database using either approach:
- **Option A (Provided SQL Dump):** Create an empty database in SQL Server and execute the delivered `.sql` database dump script to restore the full schema and initial data.
- **Option B (EF Core Migrations):** Run `dotnet ef database update` from the project root after configuring `DefaultConnection`.

### 4. Run the Application
```bash
dotnet restore
dotnet run
```
