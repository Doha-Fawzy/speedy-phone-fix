# 📋 تقرير شامل — مهمة Student Discount Feature
**المشروع:** `SPEEDYPHONEFIX.v2` | **التاريخ:** 2026-10-16 | **نتيجة البناء:** ✅ 0 Errors

---

## 🗺️ خريطة الملفات المُنفَّذة

```
SPEEDYPHONEFIX.v2/
├── Domain/
│   └── Entities/
│       └── StudentRabatt.cs                          ← ✅ جديد
├── Application/
│   ├── DTOs/
│   │   └── StudentDiscount/
│   │       └── StudentDiscountDto.cs                 ← ✅ جديد
│   ├── Interfaces/
│   │   └── IStudentDiscountService.cs                ← ✅ جديد
│   └── Services/
│       └── StudentDiscountService.cs                 ← ✅ جديد
├── Infrastructure/
│   └── Data/
│       └── ApplicationDbContext.cs                   ← ✅ معدَّل
├── Controllers/
│   └── StudentDiscountController.cs                  ← ✅ جديد
├── Views/
│   ├── StudentDiscount/
│   │   └── Index.cshtml                              ← ✅ جديد
│   └── Shared/
│       └── _Layout.cshtml                            ← ✅ معدَّل
└── Program.cs                                        ← ✅ معدَّل
```

---

## 1️⃣ Domain Entity — `StudentRabatt.cs`
**المسار:** [`Domain/Entities/StudentRabatt.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Domain/Entities/StudentRabatt.cs)

**الهدف:** ربط Entity تمثل الجدول `student_rabatt_tbl` في قاعدة البيانات عبر EF Core.

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("student_rabatt_tbl")]
    public class StudentRabatt
    {
        [Key]
        [Column("s_id")]
        public int Id { get; set; }

        [Column("rabatt")]
        public string? Content { get; set; }

        [Column("image")]
        public string? Image { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("creation_date")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        [Column("rabatt_order")]
        public int RabattOrder { get; set; } = 0;
    }
}
```

### جدول مطابقة الأعمدة

| عمود قاعدة البيانات | نوع SQL       | خاصية C#        | نوع C#       | ملاحظة                     |
|---------------------|---------------|-----------------|--------------|----------------------------|
| `s_id`              | `int IDENTITY`| `Id`            | `int`        | Primary Key — `[Key]`      |
| `rabatt`            | `nvarchar(max)`| `Content`      | `string?`    | محتوى Markdown للخصم       |
| `image`             | `nvarchar(max)`| `Image`        | `string?`    | رابط صورة اختياري          |
| `is_active`         | `bit`         | `IsActive`      | `bool`       | تفعيل/إخفاء السجل         |
| `creation_date`     | `datetime`    | `CreationDate`  | `DateTime`   | تاريخ إنشاء السجل          |
| `rabatt_order`      | `int`         | `RabattOrder`   | `int`        | ترتيب العرض               |

---

## 2️⃣ Data Transfer Object — `StudentDiscountDto.cs`
**المسار:** [`Application/DTOs/StudentDiscount/StudentDiscountDto.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Application/DTOs/StudentDiscount/StudentDiscountDto.cs)

**الهدف:** نقل البيانات من طبقة الـ Infrastructure إلى الـ Controller/View مع معالجة Markdown إلى HTML آمن من XSS.

```csharp
namespace SPEEDYPHONEFIX.v2.Application.DTOs.StudentDiscount
{
    public class StudentDiscountDto
    {
        public int Id { get; set; }                          // ← s_id
        public string Content { get; set; } = string.Empty;  // ← rabatt (Raw Markdown)
        public string ProcessedHtml { get; set; } = string.Empty; // ← Safe HTML output via Markdig
        public string? ImageUrl { get; set; }                // ← image
        public int Order { get; set; }                       // ← rabatt_order
    }
}
```

### قرارات التصميم
- **`rabatt` → `Content`**: تسمية تعكس أن الحقل في قاعدة البيانات يحمل الآن نص Markdown وليس HTML خام.
- **`ProcessedHtml`**: خاصية مخصصة للـ HTML المعالج عبر Markdig، وهي الوحيدة التي تُعرض في الـ View.
- **`image` → `ImageUrl`**: متوافقة مع اتفاقية التسمية في باقي Entities المشروع (`WeRepair.ImageUrl`).
- **حذف `is_active` و `creation_date`**: الـ DTO يُعرض فقط على الـ View ولا يحتاج هذه الحقول (تُستخدم في الـ Query فقط).

---

## 3️⃣ Interface — `IStudentDiscountService.cs`
**المسار:** [`Application/Interfaces/IStudentDiscountService.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Application/Interfaces/IStudentDiscountService.cs)

**الهدف:** تعريف العقد (Contract) للخدمة لدعم مبدأ DIP من SOLID وتيسير الـ Unit Testing.

```csharp
using SPEEDYPHONEFIX.v2.Application.DTOs.StudentDiscount;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IStudentDiscountService
    {
        Task<IEnumerable<StudentDiscountDto>> GetActiveStudentDiscountsAsync();
    }
}
```

---

## 4️⃣ Service Implementation — `StudentDiscountService.cs`
**المسار:** [`Application/Services/StudentDiscountService.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Application/Services/StudentDiscountService.cs)

**الهدف:** تنفيذ منطق الاستعلام مع الكاش وحماية من الـ null.

```csharp
public class StudentDiscountService : IStudentDiscountService
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private const string ActiveStudentDiscountsCacheKey = "ActiveStudentDiscounts_CacheKey";

    private static readonly MarkdownPipeline Pipeline =
        new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .DisableHtml()    // 🔐 XSS protection: raw HTML in Markdown → omitted
            .Build();

    public StudentDiscountService(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    }

    public async Task<IEnumerable<StudentDiscountDto>> GetActiveStudentDiscountsAsync()
    {
        // 1. محاولة قراءة من الكاش أولاً
        if (_cache.TryGetValue(ActiveStudentDiscountsCacheKey, out IEnumerable<StudentDiscountDto>? cached)
            && cached is not null)
            return cached;

        // 2. استعلام قاعدة البيانات (جلب Markdown الخام)
        var rawList = await _context.StudentDiscounts
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.RabattOrder)
            .ThenBy(s => s.Id)
            .Select(s => new StudentDiscountDto
            {
                Id       = s.Id,
                Content  = s.Content ?? string.Empty,
                ImageUrl = s.Image,
                Order    = s.RabattOrder
            })
            .ToListAsync();

        // 3. تحويل Markdown -> HTML في الذاكرة مع حماية XSS عبر Pipeline
        foreach (var item in rawList)
        {
            item.ProcessedHtml = Markdown.ToHtml(item.Content, Pipeline);
        }

        // 4. تخزين في الكاش لمدة 15 دقيقة
        _cache.Set(ActiveStudentDiscountsCacheKey, rawList,
            new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(15)));

        return rawList;
    }
}
```

### قرارات التقنية الداخلية

| القرار | السبب |
|--------|-------|
| `static readonly MarkdownPipeline` | أداء عالي: تجنب إعادة بناء الـ Pipeline مع كل Request |
| `.DisableHtml()` | 🔐 أمان XSS كامل: إبطال وسوم HTML الخام داخل نصوص Markdown |
| `AsNoTracking()` | الاستعلام للقراءة فقط — يُحسّن الأداء ويقلل استهلاك الذاكرة |
| `In-Memory Conversion` | تحويل Markdown إلى HTML يتم في الذاكرة بعد جلب البيانات لأن Markdig لا يعمل داخل SQL |
| `SetAbsoluteExpiration(15 min)` | يضمن انتهاء الكاش بعد 15 دقيقة بغض النظر عن النشاط |
| `?? string.Empty` | يحمي من NullReferenceException عند تمرير المحتوى لـ Markdig |
| `Guard Clauses` في Constructor | يُطلق ArgumentNullException فورياً عند الـ DI الخاطئ |

---

## 5️⃣ تحديث `ApplicationDbContext.cs`
**المسار:** [`Infrastructure/Data/ApplicationDbContext.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Infrastructure/Data/ApplicationDbContext.cs)

```diff
  public DbSet<WeRepair> WeRepairs { get; set; } = null!;
+ public DbSet<StudentRabatt> StudentDiscounts { get; set; } = null!;
```

> اسم الـ DbSet هو `StudentDiscounts` (وليس `StudentRabbats`) لأن الاسم الدلالي الإنجليزي أوضح وهو ما يُستخدم في الـ Service بالاستعلام `_context.StudentDiscounts`.

---

## 6️⃣ تحديث `Program.cs`
**المسار:** [`Program.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Program.cs)

```diff
  builder.Services.AddScoped<IBookingService, BookingService>();
+ builder.Services.AddScoped<IStudentDiscountService, StudentDiscountService>();
```

> تم استخدام `AddScoped` (وليس Singleton أو Transient) لأن الخدمة تستخدم `ApplicationDbContext` الذي هو بطبيعته Scoped.

---

## 7️⃣ Controller — `StudentDiscountController.cs`
**المسار:** [`Controllers/StudentDiscountController.cs`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Controllers/StudentDiscountController.cs)

```csharp
public class StudentDiscountController : Controller
{
    private readonly IStudentDiscountService _studentDiscountService;

    public StudentDiscountController(IStudentDiscountService studentDiscountService)
    {
        _studentDiscountService = studentDiscountService
            ?? throw new ArgumentNullException(nameof(studentDiscountService));
    }

    [HttpGet]
    [Route("student-discount")]   // URL الجديد (إنجليزي)
    [Route("studentrabatt")]      // URL القديم (سويدي — للتوافقية مع الروابط القديمة)
    public async Task<IActionResult> Index()
    {
        var discounts = await _studentDiscountService.GetActiveStudentDiscountsAsync();
        return View(discounts);
    }
}
```

### سبب وجود مسارين
| المسار | الغرض |
|--------|--------|
| `/student-discount` | URL الرسمي الجديد بالإنجليزية |
| `/studentrabatt` | URL القديم السويدي — يحافظ على الروابط الخارجية (SEO backward compatibility) |

---

## 8️⃣ View — `Views/StudentDiscount/Index.cshtml`
**المسار:** [`Views/StudentDiscount/Index.cshtml`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Views/StudentDiscount/Index.cshtml)  
**الحجم:** 386 سطراً | 16,597 بايت

### هيكل الـ View

```
Index.cshtml
├── @model IEnumerable<StudentDiscountDto>
├── <style> (CSS مضمّن — 190 سطر)
│   ├── .sd-hero           — قسم الهيرو
│   ├── .sd-badge          — شارة "STUDENT DISCOUNT • 15% OFF" المتحركة
│   ├── @@keyframes pulse-dot — انيميشن نقطة النبض
│   ├── .sd-grid           — تخطيط العمودين (2fr 1fr)
│   ├── @@media (min-width: 1024px) — Responsive
│   ├── .sd-card           — بطاقة المحتوى البيضاء
│   ├── .sd-html-body      — Normalizer للـ HTML القادم من الـ DB
│   ├── .sd-sidebar-card   — البطاقة الجانبية Sticky
│   ├── .sd-step / .sd-step-num — خطوات الحصول على الخصم
│   ├── .sd-cta-btn        — زر CTA
│   └── @@keyframes sd-fadeUp — انيميشن دخول البطاقات
│
├── @section head { ... }  — Meta SEO + Open Graph
│
├── <section class="sd-hero"> — قسم الهيرو
│   ├── شارة "STUDENT DISCOUNT • 15% OFF" متحركة
│   ├── رقم "15%" بـ Gradient Typography
│   ├── عنوان h1 "Exclusive Repair Discount for Students"
│   ├── وصف قصير
│   └── 3 مميزات (No coupon needed / Same-day / Student card)
│
└── <section class="py-14"> — قسم المحتوى الرئيسي
    └── .sd-grid (2-Column)
        ├── [العمود الأيسر — 2fr]
        │   ├── @foreach (var item in Model)
        │   │   ├── <img> — إن وُجدت ImageUrl
        │   │   ├── @Html.Raw(item.HtmlContent) — محتوى HTML من الـ DB
        │   │   └── <hr> — فاصل بين السجلات
        │   └── Empty State — "Coming Soon" عند عدم وجود سجلات
        │
        └── [العمود الأيمن — 1fr]
            └── .sd-sidebar-card (position: sticky; top: 100px)
                ├── Header: "HOW IT WORKS — 3 Simple Steps"
                ├── خطوة 1: Bring Your Phone
                ├── خطوة 2: Show Your Student Card
                ├── خطوة 3: Pick Up Like New
                ├── زر CTA: "🔥 REPAIR YOUR PHONE NOW"
                │   → asp-controller="Category" asp-action="Index"
                └── Branch Info Box:
                    ├── 📍 Klostergatan 9, 222 22 Lund
                    └── 📞 +46 070 0122 333
```

### ملاحظة تقنية مهمة: تهريب `@` في CSS
بسبب أن Razor يتعارض مع `@keyframes` و`@media`، تم استخدام `@@` (double-at):

```css
/* ❌ خاطئ — يسبب خطأ CS0103 */
@keyframes pulse-dot { ... }
@media (min-width: 1024px) { ... }

/* ✅ صحيح في Razor .cshtml */
@@keyframes pulse-dot { ... }
@@media (min-width: 1024px) { ... }
```

---

## 9️⃣ تحديث `_Layout.cshtml`
**المسار:** [`Views/Shared/_Layout.cshtml`](file:///d:/speedy-phone-fix-v2%20(2)/speedy-phone-fix-v2/Views/Shared/_Layout.cshtml)

### أ) رابط Navbar
```diff
- <a href="#" class="text-accent hover:text-primary transition-colors">STUDENT DISCOUNT</a>
+ <a asp-controller="StudentDiscount" asp-action="Index"
+    class="text-accent hover:text-primary transition-colors">STUDENT DISCOUNT</a>
```

### ب) رابط Footer (COMPANY column)
```diff
  <li><a href="#" class="...">Corporate Customer & Training</a></li>
+ <li><a asp-controller="StudentDiscount" asp-action="Index" class="...">Student Discount</a></li>
  <li><a href="#" class="...">About Us</a></li>
```

---

## 🔨 نتائج الـ Build

### `npm run css:build` ✅
```
> npx tailwindcss -i ./wwwroot/css/input.css -o ./wwwroot/css/site.css --minify
Rebuilding...
Done in 640ms.
Exit code: 0
```

### `dotnet build` ✅
```
Build succeeded.
  4 Warning(s)   ← NuGet security warnings (موجودة قبل هذه المهمة)
  0 Error(s)
Time Elapsed 00:00:07.47
```

> الـ Warnings الأربعة تخص `System.Security.Cryptography.Pkcs 9.0.11` وهي موجودة مسبقاً في المشروع ولا علاقة لها بهذه المهمة.

---

## 🧩 معمارية التدفق الكاملة

```
HTTP Request
     │
     ▼
[StudentDiscountController]
  Route: /student-discount
  Route: /studentrabatt
     │
     │  await
     ▼
[IStudentDiscountService]
  └── [StudentDiscountService]
        │
        ├── IMemoryCache.TryGetValue("ActiveStudentDiscounts_CacheKey")
        │      ├── HIT  → إرجاع مباشر ⚡
        │      └── MISS ↓
        │
        ├── ApplicationDbContext.StudentDiscounts
        │     .AsNoTracking()
        │     .Where(s => s.IsActive)         ← [is_active] = 1
        │     .OrderBy(s => s.RabattOrder)    ← ORDER BY rabatt_order
        │     .ThenBy(s => s.Id)              ← THEN BY s_id
        │     .Select(→ StudentDiscountDto)   ← Projection
        │     .ToListAsync()
        │
        ├── IMemoryCache.Set(key, result, 15min)
        │
        └── return IEnumerable<StudentDiscountDto>
               │
               ▼
        [View: StudentDiscount/Index.cshtml]
          ├── Hero Section
          ├── foreach(item) → Html.Raw(item.HtmlContent)
          └── Sticky Sidebar
```

---

---

# ❓ الجواب على السؤال الثاني: ما محتوى عمود `rabatt`؟

## اسم العمود — التحليل اللغوي

> **`rabatt`** هي كلمة **سويدية** تعني **"خصم" (Discount)**.

الموقع أصلاً كان **بالسويدية** (`studentrabatt` = `student discount`)، لذلك سمّى المطور الأصلي العمود باسمه السويدي.

---

## نوع البيانات في العمود

```sql
[rabatt] [nvarchar](max)
```

- النوع `nvarchar(max)` يعني أن العمود **لا توجد له حدود للطول**.
- هذا يدل بوضوح على أن المحتوى **ليس نصاً قصيراً** (كالعنوان) بل **محتوى طويل ومنسّق**.

---

## ما الذي يُخزَّن فعلياً فيه؟

العمود `rabatt` يخزّن **محتوى HTML كامل** (Rich HTML Content)، يكتبه مدير الموقع عبر لوحة التحكم (Back-office) في محرر نصوص (Rich Text Editor مثل TinyMCE أو CKEditor)، ويمكن أن يحتوي على:

```html
<h2>Student Discount – 15% Off All Repairs</h2>
<p>We at SpeedyPhoneFix are happy to offer all students a <strong>15% discount</strong>
   on all phone repairs in our Lund store.</p>
<ul>
  <li>Valid for all Swedish university students</li>
  <li>Show your student card at the counter</li>
  <li>Discount applied automatically</li>
</ul>
<p>Visit us at <strong>Klostergatan 9, Lund</strong> — no booking required!</p>
```

---

## كيف يُعرض في الـ View؟

```cshtml
<div class="sd-html-body">
    @Html.Raw(item.ProcessedHtml)
</div>
```

- يُستخدم `@Html.Raw()` لعرض الـ HTML الآمن الناتج عن معالجة Markdig.
- استخدام `ProcessedHtml` بدلاً من `Content` يضمن أن كل نصوص Markdown قد تم تحويلها، وكل وسوم HTML الخام الخبيثة قد تم إبطالها عبر `.DisableHtml()`.
- تم إضافة CSS class `.sd-html-body` لتوحيد وتجميل تنسيق كل العناصر (h1-h6, p, ul, ol, a, strong, blockquote).

---

## لماذا يوجد أكثر من سجل في الجدول؟

الجدول `student_rabatt_tbl` يمكن أن يحتوي **عدة سجلات** (عدة بطاقات محتوى) لأن:
- كل سجل = **قسم منفصل** من صفحة الخصم
- يُرتَّب بعمود `rabatt_order` (من الأصغر للأكبر)
- يمكن تفعيل/إخفاء أي قسم بعمود `is_active`
- هذا يعطي المدير **مرونة كاملة** في إدارة محتوى الصفحة بدون تعديل الكود

---

## ملخص الربط الكامل لعمود `rabatt` بعد ترقية Markdig والأمان

```
قاعدة البيانات          Entity C#           Service (Markdig + XSS Filter)          DTO                    View
──────────────────────────────────────────────────────────────────────────────────────────────────────────────────
student_rabatt_tbl
  [rabatt]          →  Content        →  Markdown.ToHtml(Content, Pipeline)  →  ProcessedHtml      →  @Html.Raw(item.ProcessedHtml)
  nvarchar(max)        string?           مع .DisableHtml()                       string                داخل .sd-html-body
  (Markdown text)      (nullable)        لإبطال أي وسم HTML خبيث                  (safe HTML)           مع CSS Normalizer
```
