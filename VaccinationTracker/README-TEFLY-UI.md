# Tefly UI — Front-End Setup

## English

### Prerequisites
- [Node.js](https://nodejs.org/) 18+ (for Tailwind build)
- .NET 10 SDK

### Install & build CSS
```bash
cd VaccinationTracker
npm install
npm run build:css
```

This generates `wwwroot/css/tefly.min.css` from `wwwroot/css/app.css`.

### Production layout (optional)
In `Views/Shared/_Layout.cshtml`, replace the Tailwind CDN block with:
```html
<link rel="stylesheet" href="~/css/tefly.min.css" asp-append-version="true" />
```

### Features
- **Bilingual:** `wwwroot/locales/en.json` & `ar.json` + `tefly-i18n.js`
- **Themes:** Light / dark via `tefly-app.js` + `localStorage`
- **Stack:** Tailwind 3.4, Alpine.js 3, glassmorphism design system

### Database migration (profile & provider fields)

After pulling, run:

```bash
dotnet ef migrations add TeflyProfileAndProviders --project VaccinationTracker.DAL --startup-project VaccinationTracker
dotnet ef database update --project VaccinationTracker.DAL --startup-project VaccinationTracker
```

### Key files
| File | Purpose |
|------|---------|
| `tailwind.config.js` | Design tokens & content paths |
| `Views/Shared/_Layout.cshtml` | Shell, nav, profile, notifications |
| `Views/Home/Dashboard.cshtml` | Parent dashboard |
| `Views/Account/Login.cshtml` | Glass login + baby eye-tracking |
| `Views/Account/Register.cshtml` | Step register + password strength |
| `Views/Account/Profile.cshtml` | Parent profile view/edit |
| `Areas/Admin/Views/HealthcareProviders/Index.cshtml` | Admin CRUD |
| `Views/HealthcareProvider/Details.cshtml` | Provider details (read-only) |
| `wwwroot/js/tefly-i18n.js` | JSON i18n + RTL |
| `wwwroot/js/tefly-app.js` | Theme, progress rings |

---

## العربية

### المتطلبات
- Node.js 18+
- .NET 10 SDK

### تثبيت وبناء CSS
```bash
cd VaccinationTracker
npm install
npm run build:css
```

### الملفات الرئيسية
- `tailwind.config.js` — إعدادات التصميم
- `_Layout.cshtml` — الهيكل والقائمة
- `Dashboard.cshtml` — لوحة التحكم
- `locales/ar.json` و `en.json` — الترجمة
