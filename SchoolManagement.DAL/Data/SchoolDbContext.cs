using Microsoft.EntityFrameworkCore;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.DAL.Data;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {

    }

    public virtual DbSet<AcademicTerm> AcademicTerms { get; set; }

    public virtual DbSet<AcademicYear> AcademicYears { get; set; }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<AttendanceSession> AttendanceSessions { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ClassCourse> ClassCourses { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseOffering> CourseOfferings { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamType> ExamTypes { get; set; }

    public virtual DbSet<Fee> Fees { get; set; }

    public virtual DbSet<FeeStructure> FeeStructures { get; set; }

    public virtual DbSet<Installment> Installments { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Period> Periods { get; set; }

    public virtual DbSet<RegistrationDocumentRequirement> RegistrationDocumentRequirements { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Stage> Stages { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentAttendance> StudentAttendances { get; set; }

    public virtual DbSet<StudentCourseEnrollment> StudentCourseEnrollments { get; set; }

    public virtual DbSet<StudentCourseResult> StudentCourseResults { get; set; }

    public virtual DbSet<StudentDocument> StudentDocuments { get; set; }

    public virtual DbSet<StudentExam> StudentExams { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TeacherAttendance> TeacherAttendances { get; set; }

    public virtual DbSet<TeacherCourseAssignment> TeacherCourseAssignments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WeeklySchedule> WeeklySchedules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicTerm>(entity =>
        {
            entity.HasKey(e => e.AcademicTermId).HasName("PK__Academic__F667F2FC168822BA");

            entity.HasIndex(e => new { e.AcademicYearId, e.Name }, "idx_AcademicTerms_AcademicYearId_Name").IsUnique();

            entity.HasIndex(e => new { e.AcademicYearId, e.TermOrder }, "idx_AcademicTerms_AcademicYearId_TermOrder").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.AcademicTerms)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AcademicTerms_AcademicYears");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.AcademicTerms)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_AcademicTerms_CreatedByUser");
        });

        modelBuilder.Entity<AcademicYear>(entity =>
        {
            entity.HasKey(e => e.AcademicYearId).HasName("PK__Academic__C54C7A0113EB0FFA");

            entity.HasIndex(e => e.Name, "UQ_AcademicYears_Name").IsUnique();

            entity.HasIndex(e => e.IsActive, "UX_AcademicYears_OnlyOneActive")
                .IsUnique()
                .HasFilter("([IsActive]=(1))");

            entity.Property(e => e.Name).HasMaxLength(30);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.AcademicYears)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_AcademicYears_CreatedByUser");
        });

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_ActivityLogs_NoUpdate");
                    tb.HasTrigger("trg_ActivityLogs_RetentionDelete");
                });

            entity.HasIndex(e => new { e.ActorUserId, e.CreatedAt }, "idx_ActivityLogs_Actor").IsDescending(false, true);

            entity.HasIndex(e => e.CreatedAt, "idx_ActivityLogs_CreatedAt");

            entity.HasIndex(e => new { e.OwnerTeacherId, e.CreatedAt }, "idx_ActivityLogs_Owner").IsDescending(false, true);

            entity.HasIndex(e => new { e.TableName, e.RecordId }, "idx_ActivityLogs_Table_Record");

            entity.Property(e => e.ActorRole).HasMaxLength(50);
            entity.Property(e => e.ActorUsername)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.TableName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AttendanceSession>(entity =>
        {
            entity.HasKey(e => e.AttendanceSessionId).HasName("PK__Attendan__AF3ABC374AD251B8");

            entity.HasIndex(e => e.TeacherId, "idx_AttendanceSessions_TeacherId");

            entity.HasIndex(e => new { e.WeeklyScheduleId, e.AttendanceDate }, "idx_AttendanceSessions_WeeklyScheduleId_AttendanceDate").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.AttendanceSessions)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_AttendanceSessions_CreatedByUser");

            entity.HasOne(d => d.Teacher).WithMany(p => p.AttendanceSessions)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendanceSessions_Teachers");

            entity.HasOne(d => d.WeeklySchedule).WithMany(p => p.AttendanceSessions)
                .HasForeignKey(d => d.WeeklyScheduleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendanceSessions_WeeklySchedules");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Classes_Log"));

            entity.HasIndex(e => e.HomeroomTeacherId, "idx_Classes_HomeroomTeacherId");

            entity.HasIndex(e => new { e.StageId, e.ClassName }, "idx_Classes_StageId_Name").IsUnique();

            entity.Property(e => e.ClassId).ValueGeneratedOnAdd();
            entity.Property(e => e.ClassName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Classes)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Classes_CreatedByUser");

            entity.HasOne(d => d.HomeroomTeacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.HomeroomTeacherId)
                .HasConstraintName("FK_Classes_HomeroomTeacher");

            entity.HasOne(d => d.Stage).WithMany(p => p.Classes)
                .HasForeignKey(d => d.StageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Classes_Stages");
        });

        modelBuilder.Entity<ClassCourse>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_ClassCourses_Log"));

            entity.HasIndex(e => e.Code, "UQ_ClassCourses_Code").IsUnique();

            entity.HasIndex(e => new { e.CourseId, e.ClassId }, "UX_ClassCourses_Course_Class").IsUnique();

            entity.HasIndex(e => e.ClassId, "idx_ClassCourses_ClassId");

            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(400);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Class).WithMany(p => p.ClassCourses)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassCourses_Classes");

            entity.HasOne(d => d.Course).WithMany(p => p.ClassCourses)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassCourses_Courses");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ClassCourses)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_ClassCourses_CreatedBy");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Courses__C92D71A7CB311D2B");

            entity.ToTable(tb => tb.HasTrigger("trg_Courses_Log"));

            entity.HasIndex(e => e.Name, "UQ_Courses_Name").IsUnique();

            entity.Property(e => e.CourseId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Courses)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Courses_CreatedByUser");
        });

        modelBuilder.Entity<CourseOffering>(entity =>
        {
            entity.HasKey(e => e.CourseOfferingId).HasName("PK__CourseOf__AF9ECFB2423B931E");

            entity.ToTable(tb => tb.HasTrigger("trg_CourseOfferings_Log"));

            entity.HasIndex(e => new { e.ClassCourseId, e.AcademicTermId }, "idx_CourseOfferings_ClassCourseId_AcademicTermId").IsUnique();

            entity.HasOne(d => d.AcademicTerm).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.AcademicTermId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseOfferings_AcademicTerms");

            entity.HasOne(d => d.ClassCourse).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.ClassCourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseOfferings_ClassCourses");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_CourseOfferings_CreatedByUser");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.HasKey(e => e.DocumentTypeId).HasName("PK__Document__DBA390E1B364A1B4");

            entity.Property(e => e.DocumentTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId).HasName("PK__Enrollme__7F68771B3A081CEA");

            entity.ToTable(tb => tb.HasTrigger("trg_Enrollments_Log"));

            entity.HasIndex(e => new { e.SectionId, e.AcademicYearId }, "idx_Enrollments_SectionId");

            entity.HasIndex(e => new { e.StudentId, e.AcademicYearId })
                .IsUnique()
                .HasDatabaseName("UX_Enrollments_Student_AcademicYear_Active")
                .HasFilter("[Status] <> 3");
            entity.HasOne(d => d.AcademicYear).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollments_AcademicYears");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Enrollments_CreatedByUser");

            entity.HasOne(d => d.Section).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollments_Sections");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollments_Students");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__Exams__297521C7234183C3");

            entity.ToTable(tb => tb.HasTrigger("trg_Exams_Log"));

            entity.HasIndex(e => e.CourseOfferingId, "idx_Exams_CourseOfferingId");

            entity.Property(e => e.MaxGrade).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.PassGrade).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.CourseOffering).WithMany(p => p.Exams)
                .HasForeignKey(d => d.CourseOfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exams_CourseOfferings");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Exams)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Exams_CreatedByUser");

            entity.HasOne(d => d.ExamType).WithMany(p => p.Exams)
                .HasForeignKey(d => d.ExamTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exams_ExamTypes");
        });

        modelBuilder.Entity<ExamType>(entity =>
        {
            entity.HasKey(e => e.ExamTypeId).HasName("PK__ExamType__087D50F053A9B8C1");

            entity.HasIndex(e => e.Name, "UQ__ExamType__737584F6B9EA68A0").IsUnique();

            entity.Property(e => e.ExamTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.MaxGrade).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PassGrade).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Fee>(entity =>
        {
            entity.HasKey(e => e.FeeId).HasName("PK__Fees__B387B229D514BD49");

            entity.ToTable(tb => tb.HasTrigger("trg_Fees_Log"));

            entity.HasIndex(e => e.EnrollmentId, "idx_Fees_EnrollmentId").IsUnique();

            entity.HasIndex(e => e.FeeStructureId, "idx_Fees_FeeStructureId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Fees)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Fees_CreatedByUser");

            entity.HasOne(d => d.Enrollment).WithOne(p => p.Fee)
                .HasForeignKey<Fee>(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Fees_Enrollments");

            entity.HasOne(d => d.FeeStructure).WithMany(p => p.Fees)
                .HasForeignKey(d => d.FeeStructureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Fees_FeeStructures");
        });

        modelBuilder.Entity<FeeStructure>(entity =>
        {
            entity.HasKey(e => e.FeeStructureId).HasName("PK__FeeStruc__DDDC250465C93E8A");

            entity.HasIndex(e => new { e.ClassId, e.AcademicYearId }, "idx_FeeStructures_ClassId_AcademicYearId").IsUnique();

            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.FeeStructures)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeStructures_AcademicYears");

            entity.HasOne(d => d.Class).WithMany(p => p.FeeStructures)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeStructures_Classes");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.FeeStructures)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_FeeStructures_CreatedByUser");
        });

        modelBuilder.Entity<Installment>(entity =>
        {
            entity.HasKey(e => e.InstallmentId).HasName("PK__Installm__42B42D8270E6A205");

            entity.ToTable(tb => tb.HasTrigger("trg_Installments_Log"));

            entity.HasIndex(e => new { e.FeeId, e.InstallmentNo }, "UQ_Installments_FeeId_InstallmentNo").IsUnique();

            entity.HasIndex(e => new { e.DueDate, e.Status }, "idx_Installments_DueDate_Status");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Installments)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Installments_CreatedByUser");

            entity.HasOne(d => d.Fee).WithMany(p => p.Installments)
                .HasForeignKey(d => d.FeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Installments_Fees");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt, "idx_Notifications_CreatedAt");

            entity.HasIndex(e => new { e.RecipientUserId, e.IsRead, e.CreatedAt }, "idx_Notifications_Recipient").IsDescending(false, false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.EntityType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Message).HasMaxLength(400);
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.RecipientUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_Users");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A38AE76A6DA");

            entity.ToTable(tb => tb.HasTrigger("trg_Payments_Log"));

            entity.HasIndex(e => e.InstallmentId, "idx_Payments_InstallmentId");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.PaidDate).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Payments)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Payments_CreatedByUser");

            entity.HasOne(d => d.Installment).WithMany(p => p.Payments)
                .HasForeignKey(d => d.InstallmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Installments");
        });

        modelBuilder.Entity<Period>(entity =>
        {
            entity.HasKey(e => e.PeriodId).HasName("PK__Periods__E521BB16605E4EDD");

            entity.HasIndex(e => e.PeriodNumber, "UQ__Periods__9DE2129269F37DB8").IsUnique();
        });

        modelBuilder.Entity<RegistrationDocumentRequirement>(entity =>
        {
            entity.HasKey(e => e.RequirementId).HasName("PK__Registra__7DF11E5D06A789C8");

            entity.HasIndex(e => new { e.StageId, e.DocumentTypeId }, "idx_RegistrationDocumentRequirements_StageId_DocumentTypeId").IsUnique();

            entity.Property(e => e.IsRequired).HasDefaultValue(true);

            entity.HasOne(d => d.DocumentType).WithMany(p => p.RegistrationDocumentRequirements)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistrationDocumentRequirements_DocumentTypes");

            entity.HasOne(d => d.Stage).WithMany(p => p.RegistrationDocumentRequirements)
                .HasForeignKey(d => d.StageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistrationDocumentRequirements_Stages");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1AE7D9D52D");

            entity.HasIndex(e => e.Name, "UQ__Roles__737584F6C9DD58ED").IsUnique();

            entity.Property(e => e.RoleId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasIndex(e => new { e.ClassId, e.SectionName }, "idx_Sections_ClassId_Name").IsUnique();

            entity.Property(e => e.SectionId).ValueGeneratedOnAdd();
            entity.Property(e => e.SectionName).HasMaxLength(50);

            entity.HasOne(d => d.Class).WithMany(p => p.Sections)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sections_Classes");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Sections)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Sections_CreatedByUser");
        });

        modelBuilder.Entity<Stage>(entity =>
        {
            entity.Property(e => e.StageId).ValueGeneratedOnAdd();
            entity.Property(e => e.StageName).HasMaxLength(50);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52B9971726042");

            entity.ToTable(tb => tb.HasTrigger("trg_Students_Log"));

            entity.HasIndex(e => e.UserId, "UX_Students_UserId")
                .IsUnique()
                .HasFilter("([UserId] IS NOT NULL)");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SecondName).HasMaxLength(50);
            entity.Property(e => e.ThirdName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StudentCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Students_CreatedByUser");

            entity.HasOne(d => d.User).WithOne(p => p.StudentUser)
                .HasForeignKey<Student>(d => d.UserId)
                .HasConstraintName("FK_Students_Users");
        });

        modelBuilder.Entity<StudentAttendance>(entity =>
        {
            entity.HasKey(e => e.StudentAttendanceId).HasName("PK__StudentA__6342645BFBBBC593");

            entity.ToTable(tb => tb.HasTrigger("trg_StudentAttendances_Log"));

            entity.HasIndex(e => new { e.AttendanceSessionId, e.StudentId }, "idx_StudentAttendances_AttendanceSessionId_StudentId").IsUnique();

            entity.HasIndex(e => e.StudentId, "idx_StudentAttendances_StudentId");

            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.AttendanceSession).WithMany(p => p.StudentAttendances)
                .HasForeignKey(d => d.AttendanceSessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAttendances_AttendanceSessions");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StudentAttendances)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_StudentAttendances_CreatedByUser");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentAttendances)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAttendances_Students");
        });

        modelBuilder.Entity<StudentCourseEnrollment>(entity =>
        {
            entity.HasKey(e => e.StudentCourseEnrollmentId).HasName("PK__StudentC__6E1C372BA44C12FF");

            entity.HasIndex(e => e.CourseOfferingId, "idx_StudentCourseEnrollments_CourseOfferingId");

            entity.HasIndex(e => new { e.EnrollmentId, e.CourseOfferingId }, "idx_StudentCourseEnrollments_EnrollmentId_CourseOfferingId").IsUnique();

            entity.Property(e => e.Status).HasDefaultValue((byte)1);

            entity.HasOne(d => d.CourseOffering).WithMany(p => p.StudentCourseEnrollments)
                .HasForeignKey(d => d.CourseOfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourseEnrollments_CourseOfferings");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StudentCourseEnrollments)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_StudentCourseEnrollments_CreatedByUser");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.StudentCourseEnrollments)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourseEnrollments_Enrollments");
        });

        modelBuilder.Entity<StudentCourseResult>(entity =>
        {
            entity.HasKey(e => e.StudentCourseResultId).HasName("PK__StudentC__59F8DC831599FB33");

            entity.ToTable(tb => tb.HasTrigger("trg_StudentCourseResults_Log"));

            entity.HasIndex(e => e.StudentCourseEnrollmentId, "UQ__StudentC__6E1C372A06FF5616").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FinalGrade).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.MaxGrade).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.PassGrade).HasColumnType("decimal(6, 2)");

            entity.HasOne(d => d.ApprovedByUser).WithMany(p => p.StudentCourseResultApprovedByUsers)
                .HasForeignKey(d => d.ApprovedByUserId)
                .HasConstraintName("FK_StudentCourseResults_ApprovedByUser");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StudentCourseResultCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_StudentCourseResults_CreatedByUser");

            entity.HasOne(d => d.StudentCourseEnrollment).WithOne(p => p.StudentCourseResult)
                .HasForeignKey<StudentCourseResult>(d => d.StudentCourseEnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourseResults_StudentCourseEnrollments");
        });


        modelBuilder.Entity<StudentDocument>(entity =>
        {
            entity.HasKey(e => e.StudentDocumentId)
                .HasName("PK__StudentD__F22764B06D11B43B");

            entity.HasIndex(
                e => new { e.StudentId, e.DocumentTypeId },
                "idx_StudentDocuments_StudentId_DocumentTypeId")
                .IsUnique();

            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1);

            entity.Property(e => e.FilePath)
                .HasMaxLength(255);

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_StudentDocuments_Status",
                "[Status] IN (1, 2, 3, 4)"));

            entity.HasOne(d => d.CreatedByUser)
                .WithMany(p => p.StudentDocumentCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_StudentDocuments_CreatedByUser");

            entity.HasOne(d => d.DocumentType)
                .WithMany(p => p.StudentDocuments)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentDocuments_DocumentTypes");

            entity.HasOne(d => d.Student)
                .WithMany(p => p.StudentDocuments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentDocuments_Students");

            entity.HasOne(d => d.VerifiedByUser)
                .WithMany(p => p.StudentDocumentVerifiedByUsers)
                .HasForeignKey(d => d.VerifiedByUserId)
                .HasConstraintName("FK_StudentDocuments_VerifiedByUser");
        });


        modelBuilder.Entity<StudentExam>(entity =>
        {
            entity.HasKey(e => e.StudentExamId).HasName("PK__StudentE__C5794976AECE3C53");

            entity.ToTable(tb => tb.HasTrigger("trg_StudentExams_Log"));

            entity.HasIndex(e => new { e.ExamId, e.StudentCourseEnrollmentId, e.AttemptNo }, "idx_StudentExams_ExamId_StudentCourseEnrollmentId_AttemptNo").IsUnique();

            entity.HasIndex(e => e.StudentCourseEnrollmentId, "idx_StudentExams_StudentCourseEnrollmentId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Grade).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Note).HasMaxLength(500);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StudentExams)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_StudentExams_CreatedByUser");

            entity.HasOne(d => d.Exam).WithMany(p => p.StudentExams)
                .HasForeignKey(d => d.ExamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentExams_Exams");

            entity.HasOne(d => d.StudentCourseEnrollment).WithMany(p => p.StudentExams)
                .HasForeignKey(d => d.StudentCourseEnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentExams_StudentCourseEnrollments");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__Teachers__EDF25964E494178A");

            entity.ToTable(tb => tb.HasTrigger("trg_Teachers_Log"));

            entity.HasIndex(e => e.UserId, "UX_Teachers_UserId")
                .IsUnique()
                .HasFilter("([UserId] IS NOT NULL)");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SecondName).HasMaxLength(50);
            entity.Property(e => e.Specialization).HasMaxLength(70);
            entity.Property(e => e.ThirdName).HasMaxLength(50);

            entity.HasOne(d => d.User).WithOne(p => p.Teacher)
                .HasForeignKey<Teacher>(d => d.UserId)
                .HasConstraintName("FK_Teachers_Users");
        });

        modelBuilder.Entity<TeacherAttendance>(entity =>
        {
            entity.HasKey(e => e.TeacherAttendanceId).HasName("PK__TeacherA__678A48101E041FF4");

            entity.HasIndex(e => new { e.TeacherId, e.AttendanceDate }, "idx_TeacherAttendances_TeacherId_AttendanceDate").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TeacherAttendances)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_TeacherAttendances_CreatedByUser");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherAttendances)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherAttendances_Teachers");
        });

        modelBuilder.Entity<TeacherCourseAssignment>(entity =>
        {
            entity.HasKey(e => e.TeacherCourseAssignmentId).HasName("PK__TeacherC__2FEE5BB932DB97A5");

            entity.ToTable(tb => tb.HasTrigger("trg_TeacherCourseAssignments_Log"));

            entity.HasIndex(e => e.CourseOfferingId, "idx_TeacherCourseAssignments_CourseOfferingId");

            entity.HasIndex(e => new { e.TeacherId, e.CourseOfferingId }, "idx_TeacherCourseAssignments_TeacherId_CourseOfferingId").IsUnique();

            entity.HasOne(d => d.CourseOffering).WithMany(p => p.TeacherCourseAssignments)
                .HasForeignKey(d => d.CourseOfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherCourseAssignments_CourseOfferings");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TeacherCourseAssignments)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_TeacherCourseAssignments_CreatedByUser");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherCourseAssignments)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherCourseAssignments_Teachers");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CC3D94362");

            entity.ToTable(tb => tb.HasTrigger("trg_Users_Log"));

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E43E9C75AC").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(40)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<WeeklySchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__WeeklySc__9C8A5B498278C85D");

            entity.ToTable(tb =>
            {
                tb.HasTrigger("trg_WeeklySchedules_CheckTerm");
                tb.HasTrigger("trg_WeeklySchedules_Log");
            });

            entity.HasIndex(e => new { e.SectionId, e.AcademicTermId, e.DayOfWeek, e.PeriodId }, "UX_WeeklySchedules_Section_Term_Day_Period").IsUnique();

            entity.HasIndex(e => e.TeacherCourseAssignmentId, "idx_WeeklySchedules_TeacherCourseAssignmentId");

            entity.HasOne(d => d.AcademicTerm).WithMany(p => p.WeeklySchedules)
                .HasForeignKey(d => d.AcademicTermId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeeklySchedules_AcademicTerms");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WeeklySchedules)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_WeeklySchedules_CreatedByUser");

            entity.HasOne(d => d.Period).WithMany(p => p.WeeklySchedules)
                .HasForeignKey(d => d.PeriodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeeklySchedules_Periods");

            entity.HasOne(d => d.Section).WithMany(p => p.WeeklySchedules)
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeeklySchedules_Sections");

            entity.HasOne(d => d.TeacherCourseAssignment).WithMany(p => p.WeeklySchedules)
                .HasForeignKey(d => d.TeacherCourseAssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeeklySchedules_TeacherCourseAssignments");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
