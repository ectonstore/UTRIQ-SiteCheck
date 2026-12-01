# UTRIQ SiteCheck — فحص المواقع مفتوح المصدر

[English](README.md) · [الأمان](SECURITY.md) · [دليل المساهمة](CONTRIBUTING.md) · [خارطة الطريق](docs/ROADMAP.md)

**أداة مجانية ومستقلة** لفحص SEO التقني الأساسي لصفحة ويب واحدة، وتصدير تقارير تساعدك على معرفة المشكلة وطريقة إصلاحها.

> **تنبيه:** المشروع مستقل عن UTRIQ Scout التجاري؛ لا يحتوي على أكواده أو بياناته أو تكاملاته أو أسراره.

## المزايا

- اكتشاف عنوان الصفحة Title ووصف Meta والعناوين H1–H6 وCanonical وNoindex وX-Robots-Tag.
- تحليل Open Graph وكتل JSON-LD وصحة صياغتها، وإحصاء الروابط الداخلية والخارجية والصور دون Alt.
- احترام قواعد `robots.txt` قبل طلب الصفحة، والتحقق الاختياري من وجود Sitemap.
- عرض الملاحظات حسب شدتها، مع شرح المشكلة وتأثيرها وتوصية عملية للإصلاح.
- قاعدة SQLite محلية لسجل الفحوصات، وتصدير تقارير HTML وJSON.
- لوحة تحكم متجاوبة بالعربية RTL والإنجليزية مع الوضعين الداكن والفاتح.
- حماية ضد SSRF من خلال فحص العناوين وحظر الشبكات المحلية والخاصة وإعادة فحص DNS أثناء الاتصال، مع حدود للطلبات والحجم والوقت.

## متطلبات التشغيل

- تثبيت [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (الإصدار طويل الدعم LTS).
- تثبيت Node.js لتوليد Tailwind CSS اختياريًا (تعمل الواجهة الأساسية بدونه).
- Windows PowerShell، أو طرفية مكافئة على Linux/macOS.
- اتصال بالإنترنت عند استعادة حزم NuGet وnpm لأول مرة.

## تشغيل المشروع من PowerShell

```powershell
Expand-Archive .\UTRIQ-SiteCheck.zip -DestinationPath .\SiteCheck
Set-Location .\SiteCheck\UTRIQ-SiteCheck

dotnet restore .\UTRIQ.SiteCheck.sln
npm install
npm run css:build
dotnet run --project .\src\UTRIQ.SiteCheck.Web
```

افتح `http://127.0.0.1:5186` أو عنوان الاستماع الظاهر في PowerShell. تُنشئ EF Core قاعدة البيانات تلقائيًا في `App_Data/sitecheck.db`. لمطابقة المنفذ دون الاعتماد على إعدادات التشغيل:

```powershell
dotnet run --project .\src\UTRIQ.SiteCheck.Web --no-launch-profile --urls http://127.0.0.1:5186
```

## طريقة الاستخدام

1. أدخل رابط صفحة عامة مثل `https://example.org/`.
2. اضغط «ابدأ الفحص»، ثم تابع شاشة التقدم.
3. اعرض المشكلات حسب «حرجة» و«متوسطة» و«معلوماتية».
4. نزّل التقرير بصيغة HTML أو JSON وراجعه لاحقًا من سجل الفحوصات المحلي.

## البناء والاختبارات

```powershell
dotnet restore .\UTRIQ.SiteCheck.sln
dotnet build .\UTRIQ.SiteCheck.sln -c Release --no-restore
dotnet test .\UTRIQ.SiteCheck.sln -c Release --no-build
```

تتضمن الحزمة اختبارات xUnit لعينات HTML ولملف robots.txt وحظر الشبكات غير العامة وتخزين SQLite وتشغيل خط الفحص باستخدام مصدر HTTP وهمي **داخل الاختبار فقط** حتى لا يرسل اختبارات الشبكة طلبات لمواقع الآخرين.

**حالة التحقق:** لم تتوفر .NET SDK أو إمكانية تنزيلها في بيئة إنشاء الحزمة، ولذلك لم يتم تنفيذ `dotnet build` أو `dotnet test` هنا؛ لا أدّعي نجاحهما. مهمة GitHub Actions ستنفّذهما بعد رفع المشروع. توجد تعليمات التحقق في [docs/VERIFICATION.md](docs/VERIFICATION.md).

## الحدود المعروفة

هذا إصدار MVP يفحص **صفحة HTML واحدة فقط**. لا يزحف لكل صفحات الموقع، ولا يشغّل JavaScript الموجود بالصفحة، ولا يقيس Core Web Vitals أو ترتيب نتائج البحث. يُنصح بتشغيله محليًا فقط، ولا توجد مصادقة للوصول أو إدارة متعددة المستخدمين. اقرأ [القيود](docs/LIMITATIONS.md) و[تصميم الأمان](docs/SECURITY-DESIGN.md).

لقطات الشاشة غير مرفقة لأن تشغيل التطبيق فعليًا لم يكن متاحًا هنا؛ لا توجد صور مزيفة. تجد طريقة تصوير الشاشة الفعلية بعد التشغيل في [docs/screenshots/README.md](docs/screenshots/README.md).

## هيكل المشروع

- `Core`: النماذج والعقود وحماية URL.
- `Analysis`: تحليل HTML وقواعد robots ومنطق فحص SEO.
- `Infrastructure`: اتصال HTTP الآمن وقاعدة SQLite.
- `Web`: تطبيق MVC والواجهات وعامل الخلفية والتصدير.
- `tests`: اختبارات الوحدات والتكامل.

## المساهمة والترخيص

المشروع بترخيص [MIT](LICENSE). راجع [CONTRIBUTING.md](CONTRIBUTING.md) و[CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) و[SECURITY.md](SECURITY.md) قبل المشاركة. تتوفر خارطة التطوير في [docs/ROADMAP.md](docs/ROADMAP.md).
