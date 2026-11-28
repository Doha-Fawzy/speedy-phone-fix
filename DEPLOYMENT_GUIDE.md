# SpeedyPhoneFix V2 — Deployment Guide

This guide covers deploying **SPEEDYPHONEFIX.v2** (ASP.NET Core `.NET 10` MVC + MS SQL Server) to a staging or production host.

---

## Step 1: Prepare & Populate the Database

1. Create a blank **Microsoft SQL Server** database on your hosting provider (e.g., `SpeedyPhoneFix_V2`).
2. Open SQL Server Management Studio (SSMS), Azure Data Studio, your host's SQL query console, or `sqlcmd`, and execute:
   ```
   Database/SpeedyPhoneFix_Full_Dump.sql
   ```
3. This single idempotent script:
   - Creates `__EFMigrationsHistory` and applies all 13 EF Core schema migrations (tables, primary keys, foreign keys, and indexes).
   - Inserts the complete dataset with `SET IDENTITY_INSERT ... ON` in dependency order (`AdminUsers`, `category_tbl`, `sub_category_tbl`, `product_tbl`, `repair_price_tbl`, `blog_category_tbl`, `blog_post_tbl`, `contacts_tbl`, `reviews_tbl`, `seo_records_tbl`, `service_tbl`, `student_rabatt_tbl`, and `we_repair_tbl`).

> **Note on startup migrations:** On application startup, `Program.cs` runs `dbContext.Database.MigrateAsync()` and `DatabaseSeeder.SeedAsync(dbContext)`. Because `__EFMigrationsHistory` and the catalog/admin records are already populated by `SpeedyPhoneFix_Full_Dump.sql`, startup checks are safe no-ops and will not overwrite existing data.

---

## Step 2: Configure `appsettings.json` & Publish

1. Open `appsettings.json` and replace the placeholder `ConnectionStrings:DefaultConnection` with your host's SQL Server credentials:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SQL_SERVER_HOST;Database=SpeedyPhoneFix_V2;User Id=YOUR_DB_USER;Password=YOUR_DB_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
   }
   ```
   - Local development overrides are kept separate in `appsettings.Development.json` (`ASPNETCORE_ENVIRONMENT=Development`).
   - Review `OpenAI:ApiKey` in `appsettings.json` and update it if needed.
   - **reCAPTCHA (`ReCaptcha:SiteKey` & `ReCaptcha:SecretKey`):** `appsettings.json` is currently configured with Google's official test keys (`6LeIxAcTAAAAAJcZVRqyHh71UMIEGNQ_MXjiZKhI` / `6LeIxAcTAAAAAGG-vFI1TnRWxMZNFuojJ4WifJWe`) so `/contact-us` works immediately on staging domains such as `*.runasp.net`. Before deploying to production or handing over the final source archive, restore the production keys in `appsettings.json`:
     ```json
     "ReCaptcha": {
       "SiteKey": "6LcHE6wtAAAAAO5bCQBtcZ9y36kQwmfcVFL4Kk8P",
       "SecretKey": "6Ld2yeYpAAAAADRtiK7ZVWuf9I3zNZ9ZSE2KJFsY"
     }
     ```

2. Publish the application (Release configuration):
   ```powershell
   dotnet publish -c Release -o ./publish
   ```

3. Upload the entire `./publish` folder to your host, ensuring the **`wwwroot`** directory (`wwwroot/images`, `wwwroot/uploads`, `wwwroot/css/site.css`, etc.) is included intact so all relative image paths resolve properly.

---

## Step 3: Admin Login & Post-Deploy Verification

- **Admin Login Path:** `/admin/login` (e.g., `https://your-domain.com/admin/login`)
- **Admin Account Email:** `admin@speedyphonefix.net`
  - Immediately after signing in on a live host, change the admin password at `/admin/change-password`.

### Post-Deploy Verification Checklist
- [ ] **Homepage (`/`)**: Loads cleanly with categories (`ONE PLUS`, `XIAOMI`, `MACBOOK`, `HUAWEI`, `SAMSUNG`, `IPAD`, `IPHONE` text card, etc.) and styles from `wwwroot/css/site.css`.
- [ ] **Categories (`/categories` & `/categories/{slug}`)**: All categories, series filter pills, and product cards render with images and newest-first ordering.
- [ ] **Product & Repair Prices (`/products/{slug}`)**: Repair options and pricing load for migrated devices.
- [ ] **Live Search (`/api/search/live?q=iphone`)**: Returns matching products.
- [ ] **Booking / Contact (`/booking`)**: Form submission succeeds and writes to `contacts_tbl`.
- [ ] **Admin Dashboard (`/admin/login` → `/admin/dashboard`)**: Sign-in works and `/admin/products` lists products newest-first.

