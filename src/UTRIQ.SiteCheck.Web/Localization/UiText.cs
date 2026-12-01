using System.Globalization;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Web.Localization;

public static class UiText
{
    public static bool IsArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
    public static string Dir => IsArabic ? "rtl" : "ltr";
    public static string Lang => IsArabic ? "ar" : "en";
    private static readonly Dictionary<string, (string Ar, string En)> Text = new()
    {
        ["Home"] = ("الرئيسية", "Home"),
        ["Dashboard"] = ("لوحة التحكم", "Dashboard"),
        ["History"] = ("سجل الفحوصات", "Scan history"),
        ["BrandSub"] = ("أداة فحص المواقع مفتوحة المصدر", "Open-source site diagnostics"),
        ["HeroBadge"] = ("فحص Technical SEO مجاني", "Free technical SEO audit"),
        ["HeroTitle"] = ("اعرف موقعك. أصلح ما يحتاج اهتمامًا.", "Understand your site. Fix what matters."),
        ["HeroDesc"] = ("حلّل عناصر HTML، وتوجيهات الفهرسة، والروابط والصور في تقرير واحد واضح. فحص آمن ومحدود بصفحة واحدة.", "Review HTML, indexability signals, links, and images in one clear report. Safe single-page scans."),
        ["InputLabel"] = ("رابط الصفحة المراد فحصها", "Website page URL"),
        ["InputPlaceholder"] = ("https://example.com", "https://example.com"),
        ["ScanNow"] = ("ابدأ الفحص", "Start scan"),
        ["Privacy"] = ("لا نحتاج إلى تسجيل حساب أو مفاتيح API. تُخزن النتائج محليًا فقط.", "No account or API keys needed. Results are stored locally."),
        ["MetricOne"] = ("تحليل HTML", "HTML analysis"),
        ["MetricTwo"] = ("فحص robots.txt", "Robots.txt checks"),
        ["MetricThree"] = ("تقارير قابلة للتصدير", "Exportable reports"),
        ["MetricFour"] = ("مصمم لحماية الشبكات", "Network safety built in"),
        ["HistoryDesc"] = ("آخر عمليات الفحص المحفوظة على هذا الجهاز", "Recent scans saved on this device"),
        ["Empty"] = ("لم تُجرِ أي فحوصات بعد. ابدأ بأول رابط.", "No scans yet. Scan your first URL."),
        ["Page"] = ("الصفحة", "Page"),
        ["Time"] = ("التاريخ", "Date"),
        ["Status"] = ("الحالة", "Status"),
        ["Action"] = ("عرض", "View"),
        ["Queued"] = ("في الانتظار", "Queued"),
        ["Running"] = ("قيد الفحص", "Running"),
        ["Completed"] = ("مكتمل", "Completed"),
        ["Failed"] = ("فشل", "Failed"),
        ["ProgressTitle"] = ("جارٍ تحليل الصفحة", "Analyzing your page"),
        ["ProgressDesc"] = ("نتحقق أولًا من عنوان الموقع وقواعد robots.txt، ثم نحلل الصفحة ونسجّل النتائج.", "Checking network safety and robots.txt before parsing the page and saving results."),
        ["ProgressHint"] = ("عادة يستغرق الفحص لحظات. الحد الأقصى 45 ثانية.", "This usually takes a moment; the time limit is 45 seconds."),
        ["OpenResults"] = ("عرض التقرير", "View report"),
        ["Results"] = ("نتائج الفحص", "Scan results"),
        ["ResultsSub"] = ("المشكلات والتوصيات مرتبة بحسب الأهمية", "Findings and recommendations by priority"),
        ["Findings"] = ("الملاحظات", "Findings"),
        ["Critical"] = ("حرجة", "Critical"),
        ["Warning"] = ("متوسطة", "Warning"),
        ["Info"] = ("معلوماتية", "Info"),
        ["All"] = ("الكل", "All"),
        ["Recommendations"] = ("كيف تصلحها", "How to fix"),
        ["Impact"] = ("التأثير", "Impact"),
        ["ViewDetails"] = ("التفاصيل الفنية", "Technical details"),
        ["HttpStatus"] = ("رمز HTTP", "HTTP status"),
        ["ResponseTime"] = ("زمن استجابة HTTP", "HTTP response time"),
        ["Title"] = ("عنوان الصفحة", "Page title"),
        ["Description"] = ("وصف الصفحة", "Meta description"),
        ["Canonical"] = ("الرابط الأساسي", "Canonical URL"),
        ["Headings"] = ("العناوين", "Headings"),
        ["Images"] = ("الصور", "Images"),
        ["WithoutAlt"] = ("صور دون Alt", "Images missing alt"),
        ["InternalLinks"] = ("روابط داخلية", "Internal links"),
        ["ExternalLinks"] = ("روابط خارجية", "External links"),
        ["OgTags"] = ("وسوم Open Graph", "Open Graph tags"),
        ["JsonLd"] = ("كتل JSON-LD", "JSON-LD blocks"),
        ["RobotsFound"] = ("ملف robots.txt", "robots.txt"),
        ["SitemapFound"] = ("خريطة الموقع", "Sitemap"),
        ["Noindex"] = ("تعليمات Noindex", "Noindex directive"),
        ["Yes"] = ("نعم", "Yes"),
        ["No"] = ("لا", "No"),
        ["NotSet"] = ("غير محدد", "Not set"),
        ["DownloadJson"] = ("تنزيل JSON", "Download JSON"),
        ["DownloadHtml"] = ("تنزيل تقرير HTML", "Download HTML report"),
        ["NewScan"] = ("فحص جديد", "New scan"),
        ["Disclaimer"] = ("فحص صفحة واحدة فقط، ولا يقيس Core Web Vitals أو ترتيب الموقع في محركات البحث.", "Single-page check; not a Core Web Vitals test or a search ranking score."),
        ["Footer"] = ("مشروع مستقل ومفتوح المصدر بموجب MIT", "Independent open-source project · MIT"),
        ["Error"] = ("حدث خطأ غير متوقع. أعد المحاولة.", "Something unexpected happened. Please try again."),
        ["None"] = ("لا توجد ملاحظات في هذا التصنيف.", "No findings in this category."),
        ["Language"] = ("اللغة", "Language")
    };

    public static string T(string key) => Text.TryGetValue(key, out var x) ?
        IsArabic ? x.Ar : x.En : key;

    public static string State(ScanState state) => T(state.ToString());
    public static string Severity(IssueSeverity severity) => T(severity.ToString());

    private static readonly Dictionary<string, (string Summary, string Impact, string Fix)> ArabicIssues = new()
    {
        ["TITLE_MISSING"] = ("عنوان الصفحة غير موجود", "قد يعرض محرك البحث عنوانًا عامًا.", "أضف عنصر title فريدًا يصف محتوى الصفحة."),
        ["TITLE_LENGTH"] = ("طول العنوان يحتاج مراجعة", "قد يتم اقتطاع العنوان في نتائج البحث.", "اكتب عنوانًا واضحًا ومختصرًا؛ الأرقام الإرشادية ليست معيار ترتيب ثابتًا."),
        ["DESCRIPTION_MISSING"] = ("وصف Meta غير موجود", "قد تكون النتيجة أقل جذبًا للزوار.", "أضف وصفًا مفيدًا وفريدًا يناسب الصفحة."),
        ["DESCRIPTION_LENGTH"] = ("طول الوصف يحتاج مراجعة", "قد يظهر النص مختصرًا أو مبتورًا.", "اكتب وصفًا مختصرًا ودقيقًا، وطول عرضه يختلف حسب محرك البحث."),
        ["H1_MISSING"] = ("العنوان الرئيسي H1 غير موجود", "قد يصعب فهم موضوع الصفحة الرئيسي.", "أضف عنوان H1 واحدًا واضحًا لموضوع الصفحة."),
        ["H1_MULTIPLE"] = ("توجد عدة عناوين H1", "قد تؤثر في وضوح التسلسل التحريري، رغم أنها مسموحة في HTML.", "راجع ترتيب العناوين وبنية المحتوى."),
        ["HEADING_SKIPPED"] = ("يوجد تخطٍ في مستويات العناوين", "قد تصعب قراءة هيكل الصفحة باستخدام الأدوات المساعدة.", "استخدم تسلسلًا منطقيًا من H1 إلى H6."),
        ["CANONICAL_MISSING"] = ("رابط Canonical غير موجود", "قد يختار محرك البحث رابطًا أساسيًا مختلفًا.", "أضف Canonical إذا كان مناسبًا لاستراتيجية الفهرسة."),
        ["CANONICAL_INVALID"] = ("رابط Canonical غير صالح", "قد يتم تجاهله.", "استخدم رابط HTTP أو HTTPS صالحًا."),
        ["NOINDEX"] = ("تم اكتشاف أمر Noindex", "يطلب من محركات البحث عدم فهرسة الصفحة.", "أزل التوجيه فقط إذا كنت تريد فهرسة الصفحة."),
        ["OG_MISSING"] = ("وسوم Open Graph غير موجودة", "قد تظهر معاينة المشاركة بشكل غير متوقع.", "أضف og:title وog:description وog:image عند الحاجة."),
        ["JSONLD_INVALID"] = ("توجد بيانات JSON-LD غير صالحة", "لا يمكن تحليل البيانات المنظمة على هيئة JSON.", "صحح صياغة JSON في السكربت."),
        ["IMAGE_ALT_MISSING"] = ("صور دون خاصية Alt", "قد لا تتوفر بدائل وصفية للتقنيات المساعدة.", "أضف وصفًا للصور المهمة وalt فارغًا للصور الزخرفية."),
        ["ROBOTS_NOT_FOUND"] = ("لم يُعثر على robots.txt", "قواعد الزحف وخريطة الموقع غير معلنة صراحة.", "أضف ملف robots.txt مناسبًا عند الحاجة."),
        ["SITEMAP_NOT_FOUND"] = ("لم يُعثر على خريطة الموقع", "قد تصبح عملية اكتشاف الروابط أقل سهولة.", "انشر sitemap.xml وعرّفها في robots.txt."),
        ["HTTP_ERROR"] = ("استجابة HTTP غير ناجحة", "قد لا تتمكن روبوتات البحث من الوصول للصفحة.", "راجع استجابة الخادم ثم أعد الفحص."),
        ["RESPONSE_SLOW"] = ("استجابة HTTP بطيئة نسبيًا", "قد تؤثر في تجربة المستخدم.", "راجع التخزين المؤقت وأداء الخادم؛ هذا ليس قياس Core Web Vitals.")
    };

    public static string IssueSummary(SeoIssue issue) => IsArabic && ArabicIssues.TryGetValue(issue.Code, out var v) ? v.Summary : issue.Summary;
    public static string IssueImpact(SeoIssue issue) => IsArabic && ArabicIssues.TryGetValue(issue.Code, out var v) ? v.Impact : issue.Impact;
    public static string IssueFix(SeoIssue issue) => IsArabic && ArabicIssues.TryGetValue(issue.Code, out var v) ? v.Fix : issue.Recommendation;
}
