using ConferenceApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceApi.Data;

public class ConferenceDbContext : DbContext
{
    public ConferenceDbContext(DbContextOptions<ConferenceDbContext> options) : base(options) { }

    // Static lookups
    public DbSet<AllowanceType> AllowanceTypes => Set<AllowanceType>();
    public DbSet<ConferenceRequestStatus> ConferenceRequestStatuses => Set<ConferenceRequestStatus>();
    public DbSet<ConferenceEndRequestStatus> ConferenceEndRequestStatuses => Set<ConferenceEndRequestStatus>();
    public DbSet<AnnualPlanStatus> AnnualPlanStatuses => Set<AnnualPlanStatus>();
    public DbSet<PayrollStatus> PayrollStatuses => Set<PayrollStatus>();
    public DbSet<ContributionType> ContributionTypes => Set<ContributionType>();
    public DbSet<ContributionRequirement> ContributionRequirements => Set<ContributionRequirement>();
    public DbSet<EntityClassification> EntityClassifications => Set<EntityClassification>();
    public DbSet<ConferenceStatus> ConferenceStatuses => Set<ConferenceStatus>();

    // Transactional
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Conference> Conferences => Set<Conference>();
    public DbSet<AnnualPlan> AnnualPlans => Set<AnnualPlan>();
    public DbSet<OrganizerEntity> OrganizerEntities => Set<OrganizerEntity>();
    public DbSet<ConferenceTopic> ConferenceTopics => Set<ConferenceTopic>();
    public DbSet<ConferenceDepartment> ConferenceDepartments => Set<ConferenceDepartment>();
    public DbSet<ConferenceEmployee> ConferenceEmployees => Set<ConferenceEmployee>();
    public DbSet<ConferenceOrganizerEntity> ConferenceOrganizerEntities => Set<ConferenceOrganizerEntity>();
    public DbSet<ConferenceParticipationRequest> ConferenceParticipationRequests => Set<ConferenceParticipationRequest>();
    public DbSet<ConferenceEndRequest> ConferenceEndRequests => Set<ConferenceEndRequest>();
    public DbSet<Payroll> Payrolls => Set<Payroll>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Static lookups: typed integer Id, set explicitly, common shape ----
        ConfigureStaticLookup<AllowanceType>(modelBuilder);
        ConfigureStaticLookup<ConferenceRequestStatus>(modelBuilder);
        ConfigureStaticLookup<ConferenceEndRequestStatus>(modelBuilder);
        ConfigureStaticLookup<AnnualPlanStatus>(modelBuilder);
        ConfigureStaticLookup<PayrollStatus>(modelBuilder);
        ConfigureStaticLookup<ContributionType>(modelBuilder);
        ConfigureStaticLookup<ContributionRequirement>(modelBuilder);
        ConfigureStaticLookup<EntityClassification>(modelBuilder);
        ConfigureStaticLookup<ConferenceStatus>(modelBuilder);

        // ---- Transactional entities ----
        modelBuilder.Entity<Department>(b =>
        {
            b.ToTable("Department");
            b.HasKey(x => x.Id);
            b.Property(x => x.NameEn).HasMaxLength(200);
            b.Property(x => x.NameAr).HasMaxLength(200);
        });

        modelBuilder.Entity<Employee>(b =>
        {
            b.ToTable("Employee");
            b.HasKey(x => x.Id);
            b.Property(x => x.NameEn).HasMaxLength(200);
            b.Property(x => x.NameAr).HasMaxLength(200);
            b.Property(x => x.IdentityId).HasMaxLength(50);
            b.Property(x => x.JobTitle).HasMaxLength(200);
            b.Property(x => x.PhoneNumber).HasMaxLength(20);
            b.Property(x => x.Email).HasMaxLength(250);
            b.HasOne(x => x.Department).WithMany(d => d.Employees)
                .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => x.DepartmentId);
        });

        modelBuilder.Entity<Topic>(b =>
        {
            b.ToTable("Topic");
            b.HasKey(x => x.Id);
            b.Property(x => x.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Conference>(b =>
        {
            b.ToTable("Conference");
            b.HasKey(x => x.Id);
            b.Property(x => x.NameEn).HasMaxLength(300);
            b.Property(x => x.NameAr).HasMaxLength(300);
            b.Property(x => x.Description).HasMaxLength(2000);
            b.HasOne(x => x.Status).WithMany()
                .HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => x.StatusId);
            b.HasIndex(x => x.StartDate);
        });

        modelBuilder.Entity<AnnualPlan>(b =>
        {
            b.ToTable("AnnualPlan");
            b.HasKey(x => x.Id);
            b.Property(x => x.Goal).HasMaxLength(2000);
            b.HasOne(x => x.Status).WithMany()
                .HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrganizerEntity>(b =>
        {
            b.ToTable("OrganizerEntity");
            b.HasKey(x => x.Id);
            b.Property(x => x.NameEn).HasMaxLength(300);
            b.Property(x => x.NameAr).HasMaxLength(300);
            b.Property(x => x.CommunicationAddress).HasMaxLength(500);
            b.Property(x => x.EmailAddress).HasMaxLength(250);
            b.Property(x => x.PhoneNumber).HasMaxLength(20);
            b.HasOne(x => x.EntityClassification).WithMany()
                .HasForeignKey(x => x.EntityClassificationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConferenceTopic>(b =>
        {
            b.ToTable("ConferenceTopic");
            b.HasKey(x => x.Id);
            b.HasOne(x => x.Conference).WithMany(c => c.Topics).HasForeignKey(x => x.ConferenceId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Topic).WithMany().HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.ConferenceId, x.TopicId }).IsUnique();
        });

        modelBuilder.Entity<ConferenceDepartment>(b =>
        {
            b.ToTable("ConferenceDepartment");
            b.HasKey(x => x.Id);
            b.HasOne(x => x.Conference).WithMany(c => c.Departments).HasForeignKey(x => x.ConferenceId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.AnnualPlan).WithMany().HasForeignKey(x => x.AnnualPlanId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConferenceEmployee>(b =>
        {
            b.ToTable("ConferenceEmployee");
            b.HasKey(x => x.Id);
            b.HasOne(x => x.Conference).WithMany(c => c.Attendees).HasForeignKey(x => x.ConferenceId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.ConferenceId, x.EmployeeId }).IsUnique();
        });

        modelBuilder.Entity<ConferenceOrganizerEntity>(b =>
        {
            b.ToTable("ConferenceOrganizerEntity");
            b.HasKey(x => x.Id);
            b.Property(x => x.RegistrationFeeIndividual).HasPrecision(18, 4);
            b.Property(x => x.RegistrationFeeTotal).HasPrecision(18, 4);
            b.HasOne(x => x.Conference).WithMany(c => c.Organizers).HasForeignKey(x => x.ConferenceId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.OrganizerEntity).WithMany().HasForeignKey(x => x.OrganizerEntityId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ContributionType).WithMany().HasForeignKey(x => x.ContributionTypeId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ContributionRequirement).WithMany().HasForeignKey(x => x.ContributionRequirementId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConferenceParticipationRequest>(b =>
        {
            b.ToTable("ConferenceParticipationRequest");
            b.HasKey(x => x.Id);
            b.Property(x => x.Justification).HasMaxLength(2000);
            b.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Conference).WithMany().HasForeignKey(x => x.ConferenceId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConferenceEndRequest>(b =>
        {
            b.ToTable("ConferenceEndRequest");
            b.HasKey(x => x.Id);
            b.Property(x => x.Description).HasMaxLength(2000);
            b.Property(x => x.Recommendations).HasMaxLength(2000);
            b.HasOne(x => x.ConferenceParticipation).WithMany()
                .HasForeignKey(x => x.ConferenceParticipationId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payroll>(b =>
        {
            b.ToTable("Payroll");
            b.HasKey(x => x.Id);
            b.Property(x => x.Amount).HasPrecision(19, 4);
            b.Property(x => x.Justification).HasMaxLength(2000);
            b.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.AllowanceType).WithMany().HasForeignKey(x => x.AllowanceTypeId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ConferenceEndRequest).WithMany()
                .HasForeignKey(x => x.ConferenceEndRequestId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => x.EmployeeId);
            b.HasIndex(x => x.StatusId);
        });

        // ---- Static-entity seed rows (from the OML, except ConferenceStatus which is invented for the demo) ----
        SeedStaticData(modelBuilder);
    }

    private static void ConfigureStaticLookup<T>(ModelBuilder modelBuilder) where T : StaticLookup
    {
        modelBuilder.Entity<T>(b =>
        {
            b.ToTable(typeof(T).Name);
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.LabelEn).IsRequired().HasMaxLength(100);
            b.Property(x => x.LabelAr).HasMaxLength(100);
        });
    }

    private static void SeedStaticData(ModelBuilder mb)
    {
        // AllowanceType (from OML — 2 rows)
        mb.Entity<AllowanceType>().HasData(
            new AllowanceType { Id = 1, LabelEn = "Cash",          LabelAr = "نقدي",         Order = 1, IsActive = true },
            new AllowanceType { Id = 2, LabelEn = "Bank Transfer", LabelAr = "تحويل بنكي", Order = 2, IsActive = true }
        );

        // ConferenceRequestStatus (from OML — 4 rows)
        mb.Entity<ConferenceRequestStatus>().HasData(
            new ConferenceRequestStatus { Id = 1, LabelEn = "Rejected",  LabelAr = "مرفوض",   Order = 1, IsActive = true },
            new ConferenceRequestStatus { Id = 2, LabelEn = "Submitted", LabelAr = "مُرسل",   Order = 2, IsActive = true },
            new ConferenceRequestStatus { Id = 3, LabelEn = "Approved",  LabelAr = "موافق",   Order = 3, IsActive = true },
            new ConferenceRequestStatus { Id = 4, LabelEn = "Closed",    LabelAr = "مغلق",    Order = 4, IsActive = true }
        );

        // ConferenceEndRequestStatus (from OML — 5 rows, Id 3 skipped exactly as source)
        mb.Entity<ConferenceEndRequestStatus>().HasData(
            new ConferenceEndRequestStatus { Id = 1, LabelEn = "Submitted",       LabelAr = "مُرسل",       Order = 1, IsActive = true },
            new ConferenceEndRequestStatus { Id = 2, LabelEn = "Rejected",        LabelAr = "مرفوض",       Order = 2, IsActive = true },
            new ConferenceEndRequestStatus { Id = 4, LabelEn = "Completed",       LabelAr = "مكتمل",       Order = 4, IsActive = true },
            new ConferenceEndRequestStatus { Id = 5, LabelEn = "Under Review",    LabelAr = "قيد المراجعة", Order = 5, IsActive = true },
            new ConferenceEndRequestStatus { Id = 6, LabelEn = "Settlement Done", LabelAr = "تمت التسوية", Order = 6, IsActive = true }
        );

        // AnnualPlanStatus (from OML — 3 rows)
        mb.Entity<AnnualPlanStatus>().HasData(
            new AnnualPlanStatus { Id = 1, LabelEn = "Submitted", LabelAr = "مُرسل",  Order = 1, IsActive = true },
            new AnnualPlanStatus { Id = 2, LabelEn = "Approved",  LabelAr = "موافق",  Order = 2, IsActive = true },
            new AnnualPlanStatus { Id = 3, LabelEn = "Rejected",  LabelAr = "مرفوض",  Order = 3, IsActive = true }
        );

        // PayrollStatus (from OML — 3 rows)
        mb.Entity<PayrollStatus>().HasData(
            new PayrollStatus { Id = 1, LabelEn = "Under Review", LabelAr = "قيد المراجعة", Order = 1, IsActive = true },
            new PayrollStatus { Id = 2, LabelEn = "Rejected",     LabelAr = "مرفوض",        Order = 2, IsActive = true },
            new PayrollStatus { Id = 3, LabelEn = "Approved",     LabelAr = "موافق",        Order = 3, IsActive = true }
        );

        // ContributionType (from OML — 3 rows)
        mb.Entity<ContributionType>().HasData(
            new ContributionType { Id = 1, LabelEn = "Member",                          LabelAr = "عضو",                       Order = 1, IsActive = true },
            new ContributionType { Id = 2, LabelEn = "Participation By Specialization", LabelAr = "مشاركه بحكم الاختصاص",     Order = 2, IsActive = true },
            new ContributionType { Id = 3, LabelEn = "Other",                           LabelAr = "أخرى",                     Order = 3, IsActive = true }
        );

        // ContributionRequirement (from OML — 2 rows)
        mb.Entity<ContributionRequirement>().HasData(
            new ContributionRequirement { Id = 1, LabelEn = "Research Paper", LabelAr = "ورقة عمل", Order = 1, IsActive = true },
            new ContributionRequirement { Id = 2, LabelEn = "Presentation",   LabelAr = "عرض",       Order = 2, IsActive = true }
        );

        // EntityClassification (from OML — 2 rows)
        mb.Entity<EntityClassification>().HasData(
            new EntityClassification { Id = 1, LabelEn = "Governmental", LabelAr = "حكومي", Order = 1, IsActive = true },
            new EntityClassification { Id = 2, LabelEn = "Private",      LabelAr = "خاص",   Order = 2, IsActive = true }
        );

        // ConferenceStatus — invented for the demo (the source data set had 0 rows).
        // Replace with the real values once the business owner confirms them.
        mb.Entity<ConferenceStatus>().HasData(
            new ConferenceStatus { Id = 1, LabelEn = "Planned",    LabelAr = "مخطط",   Order = 1, IsActive = true },
            new ConferenceStatus { Id = 2, LabelEn = "Active",     LabelAr = "نشط",    Order = 2, IsActive = true },
            new ConferenceStatus { Id = 3, LabelEn = "Completed",  LabelAr = "مكتمل",  Order = 3, IsActive = true },
            new ConferenceStatus { Id = 4, LabelEn = "Cancelled",  LabelAr = "ملغي",   Order = 4, IsActive = true }
        );
    }
}
