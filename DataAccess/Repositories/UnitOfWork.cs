using Core.Interfaces.Repositories;
using DataAccess.Context;

namespace DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SchoolDbContext _context;

        public IUserRepository Users { get; }
        public IEmployeeRepository Employees { get; }
        public IStudentRepository Students { get; }
        public IGuardianRepository Guardians { get; }
        public IAcademicYearRepository AcademicYears { get; }
        public ISemesterRepository Semesters { get; }
        public ISectionRepository Sections { get; }
        public ISubjectRepository Subjects { get; }
        public IClassSubjectRepository ClassSubjects { get; }
        public IEnrollmentRepository Enrollments { get; }
        public IAttendanceRepository Attendances { get; }
        public IAssessmentRepository Assessments { get; }
        public IGradeRepository Grades { get; }
        public IInstallmentRepository Installments { get; }
        public IPaymentRepository Payments { get; }

        public UnitOfWork(SchoolDbContext context)
        {
            _context = context;

            Users = new UserRepository(context);
            Employees = new EmployeeRepository(context);
            Students = new StudentRepository(context);
            Guardians = new GuardianRepository(context);
            AcademicYears = new AcademicYearRepository(context);
            Semesters = new SemesterRepository(context);
            Sections = new SectionRepository(context);
            Subjects = new SubjectRepository(context);
            ClassSubjects = new ClassSubjectRepository(context);
            Enrollments = new EnrollmentRepository(context);
            Attendances = new AttendanceRepository(context);
            Assessments = new AssessmentRepository(context);
            Grades = new GradeRepository(context);
            Installments = new InstallmentRepository(context);
            Payments = new PaymentRepository(context);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
