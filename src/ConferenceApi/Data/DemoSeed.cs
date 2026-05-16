using Bogus;
using ConferenceApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceApi.Data;

/// <summary>
/// Seeds realistic demo data on first run if the transactional tables are
/// empty. The static-entity rows are seeded by EF Core migrations via
/// <see cref="ConferenceDbContext"/> HasData; this class adds employees,
/// conferences, payrolls, and the data that ties them together.
/// </summary>
public static class DemoSeed
{
    public static async Task EnsureSeededAsync(ConferenceDbContext db, CancellationToken ct = default)
    {
        if (await db.Employees.AnyAsync(ct))
        {
            return; // already seeded
        }

        // Use a fixed Bogus seed so the demo data is identical across deploys.
        Randomizer.Seed = new Random(20260311);

        // --- Departments (hand-curated bilingual names; Bogus' Arabic is unreliable) ---
        var departments = new[]
        {
            new Department { NameEn = "Engineering",       NameAr = "الهندسة" },
            new Department { NameEn = "Human Resources",   NameAr = "الموارد البشرية" },
            new Department { NameEn = "Finance",           NameAr = "المالية" },
            new Department { NameEn = "Operations",        NameAr = "العمليات" },
            new Department { NameEn = "Information Tech.", NameAr = "تقنية المعلومات" },
            new Department { NameEn = "Legal Affairs",     NameAr = "الشؤون القانونية" },
        };
        await db.Departments.AddRangeAsync(departments, ct);
        await db.SaveChangesAsync(ct);

        // --- Employees (hand-curated AR + EN pairs, mixed across departments) ---
        var employeeSeeds = new (string En, string Ar, string Job, string JobAr)[]
        {
            ("Ahmed Al-Rashid",     "أحمد الراشد",     "Senior Engineer",        "مهندس أول"),
            ("Fatima Al-Zahra",     "فاطمة الزهراء",   "HR Director",            "مدير الموارد البشرية"),
            ("Mohammed Bin Saeed",  "محمد بن سعيد",   "Finance Manager",        "مدير المالية"),
            ("Layla Al-Mansoori",   "ليلى المنصوري", "Operations Lead",        "قائد العمليات"),
            ("Khalid Al-Hashimi",   "خالد الهاشمي",   "Software Architect",     "مهندس برمجيات"),
            ("Aisha Al-Marri",      "عائشة المري",     "Legal Counsel",          "مستشار قانوني"),
            ("Omar Al-Nuaimi",      "عمر النعيمي",   "Project Manager",        "مدير مشروع"),
            ("Maryam Al-Suwaidi",   "مريم السويدي", "Data Analyst",           "محلل بيانات"),
            ("Yusuf Al-Falasi",     "يوسف الفلاسي", "Network Administrator",  "مسؤول شبكات"),
            ("Hessa Al-Qubaisi",    "حصة القبيسي",   "Accountant",             "محاسب"),
            ("Saif Al-Mazrouei",    "سيف المزروعي",   "DevOps Engineer",        "مهندس DevOps"),
            ("Noura Al-Kaabi",      "نورة الكعبي",     "Talent Acquisition",     "اكتساب المواهب"),
            ("Rashid Al-Shamsi",    "راشد الشامسي",   "Procurement Officer",    "مسؤول مشتريات"),
            ("Shamma Al-Dhaheri",   "شما الظاهري",   "Communications Lead",    "قائد الاتصالات"),
            ("Hamad Al-Ameri",      "حمد العامري",   "Risk Officer",           "مسؤول مخاطر"),
            ("Reem Al-Otaiba",      "ريم العتيبة",   "Compliance Manager",     "مدير الالتزام"),
            ("Tariq Al-Habsi",      "طارق الحبسي",   "IT Support",             "دعم تقنية المعلومات"),
            ("Sara Al-Awadhi",      "سارة العوضي",   "Senior Auditor",         "مدقق أول"),
            ("Faisal Al-Romaithi",  "فيصل الرميثي", "Cloud Architect",        "مهندس سحابة"),
            ("Mira Al-Ali",         "ميرة العلي",       "UX Designer",            "مصمم تجربة مستخدم"),
            ("Sultan Al-Mehairi",   "سلطان المهيري", "Business Analyst",       "محلل أعمال"),
            ("Latifa Al-Tayer",     "لطيفة الطاير",   "Marketing Coordinator",  "منسق تسويق"),
        };

        var phoneFaker = new Faker("en");
        var employees = new List<Employee>();
        for (int i = 0; i < employeeSeeds.Length; i++)
        {
            var (en, ar, job, jobAr) = employeeSeeds[i];
            var dept = departments[i % departments.Length];
            employees.Add(new Employee
            {
                NameEn = en,
                NameAr = ar,
                JobTitle = job,                                  // EN only for now; AR job kept in seed but not stored
                IdentityId = $"784-{2000 + i}-{1000000 + i}-{i % 10}",
                PhoneNumber = $"+9715{phoneFaker.Random.Number(10, 99)}{phoneFaker.Random.Number(100000, 999999)}",
                Email = $"{en.ToLower().Replace(" ", ".").Replace("-", "").Replace("'", "")}@example.ae",
                DepartmentId = dept.Id,
                HireDate = phoneFaker.Date.PastDateOnly(yearsToGoBack: 8, refDate: DateOnly.FromDateTime(DateTime.Today))
                                          .ToDateTime(TimeOnly.MinValue),
            });
        }
        await db.Employees.AddRangeAsync(employees, ct);
        await db.SaveChangesAsync(ct);

        // --- Conferences (bilingual, mix of past/present/future, mix of statuses) ---
        var statusIds = new[] { 1 /*Planned*/, 2 /*Active*/, 3 /*Completed*/, 4 /*Cancelled*/ };
        var conferenceSeeds = new (string En, string Ar, int Status, int MonthOffset)[]
        {
            ("Annual Engineering Summit 2026",      "قمة الهندسة السنوية 2026",          3, -8),
            ("Government Innovation Forum 2026",    "منتدى الابتكار الحكومي 2026",       3, -4),
            ("Smart Cities Conference",             "مؤتمر المدن الذكية",                 2, -1),
            ("Cybersecurity Symposium",             "ندوة الأمن السيبراني",                2,  0),
            ("Future of Public Services",           "مستقبل الخدمات العامة",              1,  2),
            ("AI & Public Administration Summit",   "قمة الذكاء الاصطناعي والإدارة العامة", 1,  4),
            ("Sustainability & Net-Zero Roundtable","طاولة مستديرة عن الاستدامة",        4, -2),
            ("Annual Procurement Conference",       "مؤتمر المشتريات السنوي",            1,  6),
        };

        var conferenceFaker = new Faker();
        var today = DateTime.Today;
        var conferences = new List<Conference>();
        foreach (var (en, ar, status, monthOffset) in conferenceSeeds)
        {
            var start = today.AddMonths(monthOffset).AddDays(conferenceFaker.Random.Number(-7, 7));
            conferences.Add(new Conference
            {
                NameEn = en,
                NameAr = ar,
                StatusId = status,
                StartDate = start,
                EndDate = start.AddDays(conferenceFaker.Random.Number(1, 4)),
                IsAnnual = conferenceFaker.Random.Bool(),
                Description = $"Bilingual program covering current themes in the {en.Split(' ')[0].ToLower()} space.",
                CountryId = 1,
                CityId = 1,
            });
        }
        await db.Conferences.AddRangeAsync(conferences, ct);
        await db.SaveChangesAsync(ct);

        // --- ConferenceEmployee join: 4-6 attendees per conference ---
        var ceLinks = new List<ConferenceEmployee>();
        foreach (var conf in conferences)
        {
            var attendees = employees.OrderBy(_ => conferenceFaker.Random.Guid()).Take(conferenceFaker.Random.Number(4, 6));
            foreach (var emp in attendees)
            {
                ceLinks.Add(new ConferenceEmployee { ConferenceId = conf.Id, EmployeeId = emp.Id });
            }
        }
        await db.ConferenceEmployees.AddRangeAsync(ceLinks, ct);
        await db.SaveChangesAsync(ct);

        // --- Payrolls (12 records, spread across employees + statuses) ---
        var payrollFaker = new Faker();
        var payrollSeeds = new List<Payroll>();
        for (int i = 0; i < 12; i++)
        {
            var emp = employees[payrollFaker.Random.Number(0, employees.Count - 1)];
            payrollSeeds.Add(new Payroll
            {
                EmployeeId = emp.Id,
                Amount = Math.Round(payrollFaker.Random.Decimal(1500m, 15000m), 2),
                AllowanceTypeId = payrollFaker.Random.Number(1, 2),
                DaysCount = payrollFaker.Random.Number(1, 7),
                Justification = payrollFaker.PickRandom(
                    "Travel allowance for conference attendance.",
                    "Per-diem covering accommodation and meals.",
                    "Reimbursement for registration fees and travel.",
                    "Bank transfer settlement against end-of-conference report."),
                StatusId = payrollFaker.Random.Number(1, 3),
                PaymentIssueDate = today.AddDays(payrollFaker.Random.Number(-90, 30)),
            });
        }
        await db.Payrolls.AddRangeAsync(payrollSeeds, ct);
        await db.SaveChangesAsync(ct);
    }
}
