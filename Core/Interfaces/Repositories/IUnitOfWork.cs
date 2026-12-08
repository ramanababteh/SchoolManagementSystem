namespace Core.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IEmployeeRepository Employees { get; }
        IStudentRepository Students { get; }
        IGuardianRepository Guardians { get; }
        IAcademicYearRepository AcademicYears { get; }
        ISemesterRepository Semesters { get; }
        ISectionRepository Sections { get; }
        ISubjectRepository Subjects { get; }
        IClassSubjectRepository ClassSubjects { get; }
        IEnrollmentRepository Enrollments { get; }
        IAttendanceRepository Attendances { get; }
        IAssessmentRepository Assessments { get; }
        IGradeRepository Grades { get; }
        IInstallmentRepository Installments { get; }
        IPaymentRepository Payments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
