namespace ConferenceWeb.Localization;

/// <summary>
/// Minimal in-memory EN/AR dictionary. Keys are short kebab-case slugs used
/// from Razor pages. For Phase 1 we deliberately avoid .resx files and the
/// IStringLocalizer plumbing; everything is one static lookup.
/// </summary>
public static class LabelDictionary
{
    private static readonly Dictionary<string, (string En, string Ar)> _data = new()
    {
        // app chrome
        ["app-title"]            = ("Conference Management",       "إدارة المؤتمرات"),
        ["nav-employees"]        = ("Employees",                    "الموظفون"),
        ["nav-conferences"]      = ("Conferences",                  "المؤتمرات"),
        ["nav-payroll"]          = ("Payroll",                      "الرواتب"),
        ["btn-login-demo"]       = ("Login (Demo)",                 "تسجيل دخول (تجريبي)"),
        ["btn-logout"]           = ("Sign out",                     "تسجيل خروج"),
        ["footer"]                = ("Migrated from OutSystems · Phase 1 Demo", "تم النقل من OutSystems · إصدار تجريبي"),

        // employees screen
        ["emp-title"]            = ("Employees",                    "الموظفون"),
        ["emp-search-ph"]        = ("Search employees…",           "ابحث عن موظف…"),
        ["emp-col-id"]           = ("ID",                            "المعرف"),
        ["emp-col-name"]         = ("Name",                          "الاسم"),
        ["emp-col-dept"]         = ("Department",                    "القسم"),
        ["emp-col-job"]          = ("Job Title",                     "المسمى الوظيفي"),
        ["emp-col-hire"]         = ("Hire Date",                     "تاريخ التعيين"),
        ["emp-col-actions"]      = ("Actions",                       "الإجراءات"),
        ["emp-btn-details"]      = ("Details",                       "تفاصيل"),
        ["emp-modal-title"]      = ("Employee details",              "بيانات الموظف"),
        ["emp-modal-en"]         = ("English",                       "بالإنجليزية"),
        ["emp-modal-ar"]         = ("Arabic",                        "بالعربية"),
        ["emp-modal-close"]      = ("Close",                         "إغلاق"),
        ["emp-empty"]            = ("No employees match your search.", "لا يوجد موظفون مطابقون لبحثك."),
        ["emp-loading"]          = ("Loading…",                      "جارٍ التحميل…"),

        // conferences screens
        ["conf-title"]           = ("Conferences",                   "المؤتمرات"),
        ["conf-status-filter"]   = ("Status",                         "الحالة"),
        ["conf-all-statuses"]    = ("All statuses",                   "كل الحالات"),
        ["conf-view"]            = ("View",                            "عرض"),
        ["conf-back"]            = ("Back to Conferences",            "العودة إلى المؤتمرات"),
        ["conf-dates"]           = ("Dates",                            "التواريخ"),
        ["conf-status"]          = ("Status",                            "الحالة"),
        ["conf-attendees"]       = ("Attendees",                          "الحضور"),
        ["conf-description"]     = ("Description",                       "الوصف"),
        ["conf-related-payrolls"]= ("Related payrolls",                  "الرواتب المرتبطة"),
        ["conf-annual"]          = ("Annual",                              "سنوي"),

        // payroll screens
        ["pay-list-title"]       = ("Payroll records",                    "سجلات الرواتب"),
        ["pay-create-title"]     = ("Create payroll",                     "إنشاء راتب"),
        ["pay-employee"]         = ("Employee",                            "الموظف"),
        ["pay-amount"]           = ("Amount (AED)",                       "المبلغ (درهم)"),
        ["pay-allowance"]        = ("Allowance type",                     "نوع البدل"),
        ["pay-days"]             = ("Days count",                          "عدد الأيام"),
        ["pay-status"]           = ("Status",                              "الحالة"),
        ["pay-issue-date"]       = ("Payment issue date",                 "تاريخ الإصدار"),
        ["pay-justification"]    = ("Justification",                       "المبرر"),
        ["pay-submit"]           = ("Create",                              "إنشاء"),
        ["pay-cancel"]           = ("Cancel",                               "إلغاء"),
        ["pay-created"]          = ("Payroll created successfully.",       "تم إنشاء الراتب بنجاح."),
        ["pay-required"]         = ("This field is required.",             "هذا الحقل مطلوب."),
        ["pay-amount-positive"]  = ("Amount must be greater than zero.",   "يجب أن يكون المبلغ أكبر من صفر."),
        ["pay-view-legacy"]      = ("View Legacy API call",                "استدعاء واجهة OutSystems القديمة"),
        ["pay-legacy-modal-title"] = ("Legacy OutSystems-shaped response",   "استجابة بصيغة OutSystems القديمة"),
        ["pay-empty"]            = ("No payroll records yet.",             "لا توجد سجلات رواتب بعد."),
        ["pay-pick-employee"]    = ("— pick an employee —",                "— اختر موظفاً —"),
        ["pay-pick-allowance"]   = ("— pick an allowance type —",          "— اختر نوع البدل —"),
        ["pay-pick-status"]      = ("— pick a status —",                    "— اختر حالة —"),

        // common
        ["common-error"]         = ("Something went wrong. Please try again.", "حدث خطأ. حاول مرة أخرى."),
        ["common-page"]          = ("Page",                                  "صفحة"),
        ["common-of"]            = ("of",                                     "من"),
        ["common-prev"]          = ("Previous",                                "السابق"),
        ["common-next"]          = ("Next",                                    "التالي"),
    };

    public static string T(string key, string lang)
    {
        if (!_data.TryGetValue(key, out var pair))
        {
            return key; // fall back to the key — easy to spot during development
        }
        return string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase) ? pair.Ar : pair.En;
    }
}
