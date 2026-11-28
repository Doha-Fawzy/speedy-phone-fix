using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Infrastructure.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            // 1. Ensure Mobile Category exists for proper relational integrity
            var mobileCategory = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "mobile");
            if (mobileCategory == null)
            {
                mobileCategory = new Category
                {
                    Name = "Mobile",
                    Slug = "mobile",
                    IsActive = true,
                    AddedDate = DateTime.UtcNow
                };
                context.Categories.Add(mobileCategory);
                await context.SaveChangesAsync();
            }

            // 2. Seed Products if empty or if target products are not present
            var iphone14Pro = await context.Products.FirstOrDefaultAsync(p => p.Slug == "iphone-14-pro");
            var iphone12 = await context.Products.FirstOrDefaultAsync(p => p.Slug == "iphone-12");

            bool hasNoProducts = !await context.Products.AnyAsync();

            if (hasNoProducts || iphone14Pro == null || iphone12 == null)
            {
                if (iphone14Pro == null)
                {
                    iphone14Pro = new Product
                    {
                        Name = "iPhone 14 Pro",
                        Slug = "iphone-14-pro",
                        CategoryId = mobileCategory.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1695048064906-69d675b367fc?q=80&w=800&auto=format&fit=crop",
                        IsActive = true,
                        BasePrice = 1859.25m,
                        AddedDate = DateTime.UtcNow
                    };
                    context.Products.Add(iphone14Pro);
                }

                if (iphone12 == null)
                {
                    iphone12 = new Product
                    {
                        Name = "iPhone 12",
                        Slug = "iphone-12",
                        CategoryId = mobileCategory.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1605236453806-6ff36851218e?q=80&w=800&auto=format&fit=crop",
                        IsActive = true,
                        BasePrice = 1499.00m,
                        AddedDate = DateTime.UtcNow
                    };
                    context.Products.Add(iphone12);
                }

                await context.SaveChangesAsync();
            }

            // 3. Seed Repair Prices if empty or if campaign services with discounts are not present
            bool hasNoRepairPrices = !await context.RepairPrices.AnyAsync();
            bool hasCampaignPrices = await context.RepairPrices.AnyAsync(rp => rp.Discount > 0);

            if (hasNoRepairPrices || !hasCampaignPrices)
            {
                var repairPrices = new[]
                {
                    // Service 1: OriginalPrice = 2479.00, Discount = 619.75 -> DiscountedPrice = 1859.25 (25% off)
                    new RepairPrice
                    {
                        ProductId = iphone14Pro.Id,
                        Title = "BAKSIDA GLASBYTE",
                        Price = 2479.00m,
                        Discount = 619.75m,
                        IsActive = true,
                        OutOfStock = false,
                        Order = 1,
                        ImageUrl = iphone14Pro.ImageUrl,
                        CreationDate = DateTime.UtcNow
                    },
                    // Service 2: OriginalPrice = 1799.00, Discount = 300.00 -> DiscountedPrice = 1499.00
                    new RepairPrice
                    {
                        ProductId = iphone12.Id,
                        Title = "SKÄRMBYTE ORGINAL",
                        Price = 1799.00m,
                        Discount = 300.00m,
                        IsActive = true,
                        OutOfStock = false,
                        Order = 2,
                        ImageUrl = iphone12.ImageUrl,
                        CreationDate = DateTime.UtcNow
                    },
                    // Service 3 (No Campaign: Discount = 0 -> Should NOT appear on Campaigns page)
                    new RepairPrice
                    {
                        ProductId = iphone14Pro.Id,
                        Title = "BATTERIBYTE",
                        Price = 999.00m,
                        Discount = 0m,
                        IsActive = true,
                        OutOfStock = false,
                        Order = 3,
                        ImageUrl = iphone14Pro.ImageUrl,
                        CreationDate = DateTime.UtcNow
                    }
                };

                context.RepairPrices.AddRange(repairPrices);
                await context.SaveChangesAsync();
            }

            // 4. Seed Default Admin User if no admin exists
            if (!await context.AdminUsers.AnyAsync())
            {
                var defaultAdmin = new AdminUser
                {
                    Email = "admin@speedyphonefix.net",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                };
                context.AdminUsers.Add(defaultAdmin);
                await context.SaveChangesAsync();
            }

            // 5. Seed Default SEO Records if none exist
            if (!await context.SeoRecords.AnyAsync())
            {
                var defaultSeoRecords = new[]
                {
                    new SeoRecord
                    {
                        SectionName = "home",
                        TitleSv = "SpeedyPhoneFix - Mobil- & Datorreparation i Stockholm",
                        DescriptionSv = "Snabb och pålitlig reparation av iPhone, Samsung, iPad och datorer. Drop-in och tidsbokning med garanti.",
                        KeywordsSv = "mobilreparation, laga iphone, skärmbyte, batteribyte, datorreparation, stockholm",
                        TitleEn = "SpeedyPhoneFix - Mobile & Computer Repair in Stockholm",
                        DescriptionEn = "Fast and reliable repair for iPhone, Samsung, iPad, and computers. Drop-in service and bookings with warranty.",
                        KeywordsEn = "phone repair, fix iphone, screen replacement, battery replacement, computer repair, stockholm",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new SeoRecord
                    {
                        SectionName = "kontakt-oss",
                        TitleSv = "Kontakta Oss - SpeedyPhoneFix Kundservice & Butiker",
                        DescriptionSv = "Hitta våra butiker, öppettider och kontaktinformation. Vi hjälper dig snabbt med reparationer och frågor.",
                        KeywordsSv = "kontakta speedyphonefix, telefonreparation kontakt, öppettider butik, kundtjänst",
                        TitleEn = "Contact Us - SpeedyPhoneFix Customer Support & Locations",
                        DescriptionEn = "Find our stores, opening hours, and contact details. We help you quickly with device repairs and inquiries.",
                        KeywordsEn = "contact speedyphonefix, phone repair contact, store hours, customer support",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new SeoRecord
                    {
                        SectionName = "tjanster",
                        TitleSv = "Våra Reparationstjänster - Mobil, Surfplatta & Dator",
                        DescriptionSv = "Omfattande reparationer för alla märken: skärmbyte, batteribyte, vattenskada och mjukvarufelsökning.",
                        KeywordsSv = "reparationstjänster, laga mobil, laga ipad, laga macbook, datorservice",
                        TitleEn = "Our Repair Services - Mobile, Tablet & Computer",
                        DescriptionEn = "Comprehensive repair services for all major brands: screen repair, battery swap, liquid damage and diagnostics.",
                        KeywordsEn = "repair services, phone fix, tablet repair, macbook fix, pc repair",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new SeoRecord
                    {
                        SectionName = "studentrabatt",
                        TitleSv = "Studentrabatt - Få 10% rabatt på reparationer hos SpeedyPhoneFix",
                        DescriptionSv = "Visa upp giltigt student-ID och få förmånliga priser på mobil- och datorreparationer.",
                        KeywordsSv = "studentrabatt mobil, billig reparation student, rabatt laga telefon, studentkortet",
                        TitleEn = "Student Discount - Get 10% Off Device Repairs at SpeedyPhoneFix",
                        DescriptionEn = "Present your valid student ID and receive exclusive discounts on smartphone and computer repairs.",
                        KeywordsEn = "student discount repair, cheap phone repair, student deals, student card",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new SeoRecord
                    {
                        SectionName = "blogg",
                        TitleSv = "Blogg & Guider - Tips och Nyheter om Teknik & Reparationer",
                        DescriptionSv = "Läs våra senaste artiklar, guider och experttips om hur du tar hand om dina enheter och sparar pengar.",
                        KeywordsSv = "teknikblogg, reparationstips, mobilguider, iphone tips, batterihälsa",
                        TitleEn = "Blog & Guides - Tech Tips, News & Repair Advice",
                        DescriptionEn = "Explore our latest articles, device guides, and expert advice on keeping your devices in peak condition.",
                        KeywordsEn = "tech blog, repair tips, smartphone guides, iphone advice, battery health",
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                context.SeoRecords.AddRange(defaultSeoRecords);
                await context.SaveChangesAsync();
            }

            // 5. Seed Reviews / Testimonials if table is empty
            if (!await context.Reviews.AnyAsync())
            {
                var seedReviews = new[]
                {
                    new Review
                    {
                        CustomerName = "Alexander Lindqvist",
                        City = "Lund",
                        Rating = 5,
                        Comment = "Bytte skärm på min iPhone 14 Pro på under 30 minuter. Otroligt professionellt bemötande och skärmen känns precis som original!",
                        IsApproved = true,
                        IsVerified = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new Review
                    {
                        CustomerName = "Emma Johansson",
                        City = "Malmö",
                        Rating = 5,
                        Comment = "Fantastisk service! Räddade min vattenskadade Samsung och fick tillbaka alla mina semesterbilder. Rekommenderas varmt!",
                        IsApproved = true,
                        IsVerified = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new Review
                    {
                        CustomerName = "Mikael Bergström",
                        City = "Lund",
                        Rating = 5,
                        Comment = "Snabbt batteribyte på min MacBook. Tydliga priser utan dolda avgifter och trevlig personal mitt på Klostergatan.",
                        IsApproved = true,
                        IsVerified = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-9)
                    },
                    new Review
                    {
                        CustomerName = "Sara Al-Mansoor",
                        City = "Staffanstorp",
                        Rating = 5,
                        Comment = "Supertrevliga och snabba! Lämnade in mobilen under lunchen och hämtade den nylagad 40 minuter senare. 10/10!",
                        IsApproved = true,
                        IsVerified = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-14)
                    },
                    new Review
                    {
                        CustomerName = "Johan Nilsson",
                        City = "Helsingborg",
                        Rating = 5,
                        Comment = "Bästa mobilreparatören i Skåne. Ärliga med vad som behövde åtgärdas och mycket konkurrenskraftiga priser.",
                        IsApproved = true,
                        IsVerified = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-21)
                    },
                    new Review
                    {
                        CustomerName = "Karin Wallin",
                        City = "Lund",
                        Rating = 5,
                        Comment = "Laddporten på min iPad var glapp. De fixade det samma eftermiddag. Väldigt nöjd med garantin och servicen!",
                        IsApproved = true,
                        IsVerified = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-28)
                    }
                };

                context.Reviews.AddRange(seedReviews);
                await context.SaveChangesAsync();
            }
        }
    }
}
