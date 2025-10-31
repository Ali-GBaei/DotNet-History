namespace DotNetHistory.Services;

public class LocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
    {
        ["en"] = new Dictionary<string, string>
        {
            ["SiteTitle"] = ".NET History",
            ["Timeline"] = "Timeline",
            ["HeroTitle"] = "The Evolution of .NET",
            ["HeroSubtitle"] = "From .NET Framework 1.0 to the latest .NET 9.0 - A journey through two decades of innovation",
            ["KeyFeatures"] = "Key Features",
            ["Advantages"] = "Advantages",
            ["Disadvantages"] = "Disadvantages",
            ["ViewDetails"] = "View Full Details →",
            ["BackToTimeline"] = "← Back to Timeline",
            ["Overview"] = "Overview",
            ["CodeExamples"] = "Code Examples",
            ["Released"] = "Released",
            ["MajorVersions"] = "Major Versions",
            ["YearsOfInnovation"] = "Years of Innovation",
            ["LTSReleases"] = "LTS Releases",
            ["CrossPlatformVersions"] = "Cross-Platform Versions",
            ["FooterText"] = "© 2025 - .NET History - A comprehensive guide to .NET evolution",
            ["AndMore"] = "And {0} more...",
            ["Language"] = "Language"
        },
        ["fa"] = new Dictionary<string, string>
        {
            ["SiteTitle"] = "تاریخچه دات نت",
            ["Timeline"] = "جدول زمانی",
            ["HeroTitle"] = "تکامل دات نت",
            ["HeroSubtitle"] = "از دات نت فریم‌ورک ۱.۰ تا جدیدترین نسخه دات نت ۹.۰ - سفری در دو دهه نوآوری",
            ["KeyFeatures"] = "ویژگی‌های کلیدی",
            ["Advantages"] = "مزایا",
            ["Disadvantages"] = "معایب",
            ["ViewDetails"] = "مشاهده جزئیات کامل ←",
            ["BackToTimeline"] = "→ بازگشت به جدول زمانی",
            ["Overview"] = "مرور کلی",
            ["CodeExamples"] = "نمونه کدها",
            ["Released"] = "تاریخ انتشار",
            ["MajorVersions"] = "نسخه‌های اصلی",
            ["YearsOfInnovation"] = "سال نوآوری",
            ["LTSReleases"] = "نسخه‌های LTS",
            ["CrossPlatformVersions"] = "نسخه‌های چند پلتفرمی",
            ["FooterText"] = "© ۱۴۰۴ - تاریخچه دات نت - راهنمای جامع تکامل دات نت",
            ["AndMore"] = "و {0} مورد دیگر...",
            ["Language"] = "زبان"
        }
    };

    public string GetString(string key, string culture = "en")
    {
        if (_translations.ContainsKey(culture) && _translations[culture].ContainsKey(key))
        {
            return _translations[culture][key];
        }
        return _translations["en"].ContainsKey(key) ? _translations["en"][key] : key;
    }

    public string GetString(string key, string culture, params object[] args)
    {
        var format = GetString(key, culture);
        return string.Format(format, args);
    }
}
