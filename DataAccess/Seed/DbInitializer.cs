using Core.Enums;
using Core.Models;
using DataAccess.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seed
{
    public class DbInitializer
    {
        private readonly SchoolDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public DbInitializer(SchoolDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            await _context.Database.MigrateAsync(cancellationToken);

            await SeedEmployeesAndUsersAsync(cancellationToken);
            await SeedAcademicStructureAsync(cancellationToken);
            await SeedGuardiansAndStudentsAsync(cancellationToken);
            await SeedEnrollmentsAsync(cancellationToken);
            await SeedClassSubjectsAndAssessmentsAsync(cancellationToken);
            await SeedGradesAndAttendanceAsync(cancellationToken);
            await SeedInstallmentsAndPaymentsAsync(cancellationToken);
        }

        private async Task SeedEmployeesAndUsersAsync(CancellationToken cancellationToken)
        {
            Employee principal = await GetOrCreateEmployeeAsync(
                "1000000001", "Adam", "Principal", "0790000001",
                new DateOnly(2024, 9, 1), Gender.Male,
                EmployeePosition.Principal, null, cancellationToken);

            Employee mathTeacher = await GetOrCreateEmployeeAsync(
                "1000000002", "Lina", "Haddad", "0790000002",
                new DateOnly(2024, 9, 1), Gender.Female,
                EmployeePosition.Teacher, "Mathematics", cancellationToken);

            Employee englishTeacher = await GetOrCreateEmployeeAsync(
                "1000000003", "Omar", "Saleh", "0790000003",
                new DateOnly(2024, 9, 1), Gender.Male,
                EmployeePosition.Teacher, "English", cancellationToken);

            Employee accountant = await GetOrCreateEmployeeAsync(
                "1000000004", "Maya", "Khalil", "0790000004",
                new DateOnly(2024, 9, 1), Gender.Female,
                EmployeePosition.Accountant, null, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            const string defaultPassword = "School@2026#Test";

            await GetOrCreateUserAsync(principal, "admin", "admin@school.com",
                UserRole.Admin, defaultPassword, isActive: true, cancellationToken);

            await GetOrCreateUserAsync(mathTeacher, "teacher.math", "teacher.math@school.com",
                UserRole.Teacher, defaultPassword, isActive: true, cancellationToken);

            await GetOrCreateUserAsync(englishTeacher, "teacher.english", "teacher.english@school.com",
                UserRole.Teacher, defaultPassword, isActive: true, cancellationToken);

            await GetOrCreateUserAsync(accountant, "accountant", "accountant@school.com",
                UserRole.Accountant, defaultPassword, isActive: true, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedAcademicStructureAsync(CancellationToken cancellationToken)
        {
            AcademicYear previousYear = await GetOrCreateAcademicYearAsync(
                "2025-2026",
                new DateOnly(2025, 9, 1),
                new DateOnly(2026, 6, 30),
                AcademicPeriodStatus.Completed,
                cancellationToken);

            AcademicYear currentYear = await GetOrCreateAcademicYearAsync(
                "2026-2027",
                new DateOnly(2026, 9, 1),
                new DateOnly(2027, 6, 30),
                AcademicPeriodStatus.Active,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await GetOrCreateSemesterAsync(previousYear.Id, "First Semester",
                new DateOnly(2025, 9, 1), new DateOnly(2026, 1, 31),
                AcademicPeriodStatus.Completed, cancellationToken);

            await GetOrCreateSemesterAsync(previousYear.Id, "Second Semester",
                new DateOnly(2026, 2, 1), new DateOnly(2026, 6, 30),
                AcademicPeriodStatus.Completed, cancellationToken);

            Semester firstSemester = await GetOrCreateSemesterAsync(
                currentYear.Id, "First Semester",
                new DateOnly(2026, 9, 1), new DateOnly(2027, 1, 31),
                AcademicPeriodStatus.Active, cancellationToken);

            await GetOrCreateSemesterAsync(currentYear.Id, "Second Semester",
                new DateOnly(2027, 2, 1), new DateOnly(2027, 6, 30),
                AcademicPeriodStatus.Planned, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await GetOrCreateSectionAsync(previousYear.Id, "A", 9, "Hall 9A", 25, cancellationToken);
            Section sectionA = await GetOrCreateSectionAsync(
                currentYear.Id, "A", 10, "Hall 10A", 25, cancellationToken);

            Section sectionB = await GetOrCreateSectionAsync(
                currentYear.Id, "B", 10, "Hall 10B", 25, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            Subject mathematics = await GetOrCreateSubjectAsync("MATH101", "Mathematics", cancellationToken);
            Subject english = await GetOrCreateSubjectAsync("ENG101", "English Language", cancellationToken);
            Subject science = await GetOrCreateSubjectAsync("SCI101", "General Science", cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            Employee mathTeacher = await _context.Employees.SingleAsync(
                e => e.NationalId == "1000000002", cancellationToken);

            Employee englishTeacher = await _context.Employees.SingleAsync(
                e => e.NationalId == "1000000003", cancellationToken);

            await GetOrCreateClassSubjectAsync(mathematics.Id, sectionA.Id, firstSemester.Id,
                mathTeacher.Id, cancellationToken);

            await GetOrCreateClassSubjectAsync(english.Id, sectionA.Id, firstSemester.Id,
                englishTeacher.Id, cancellationToken);

            await GetOrCreateClassSubjectAsync(science.Id, sectionA.Id, firstSemester.Id,
                mathTeacher.Id, cancellationToken);

            // Section B is intentionally present without assigned subjects, so it can
            // be used for basic section/enrollment tests without affecting result calculation.
            _ = sectionB;

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedGuardiansAndStudentsAsync(CancellationToken cancellationToken)
        {
            Guardian guardianOne = await GetOrCreateGuardianAsync(
                "2000000001", "Khaled", "Ahmad", "0780000001", Gender.Male, cancellationToken);

            Guardian guardianTwo = await GetOrCreateGuardianAsync(
                "2000000002", "Nour", "Ibrahim", "0780000002", Gender.Female, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await GetOrCreateStudentAsync(
                guardianOne.Id, "3000000001", "Ahmad", "Khaled",
                new DateOnly(2011, 3, 12), Gender.Male, "Amman",
                new DateOnly(2026, 9, 1), "Son", StudentStatus.Active, cancellationToken);

            await GetOrCreateStudentAsync(
                guardianOne.Id, "3000000002", "Sara", "Khaled",
                new DateOnly(2011, 7, 20), Gender.Female, "Amman",
                new DateOnly(2025, 9, 1), "Daughter", StudentStatus.Active, cancellationToken);

            await GetOrCreateStudentAsync(
                guardianTwo.Id, "3000000003", "Omar", "Nour",
                new DateOnly(2011, 5, 8), Gender.Male, "Salt",
                new DateOnly(2025, 9, 1), "Son", StudentStatus.Graduated, cancellationToken);

            await GetOrCreateStudentAsync(
                guardianTwo.Id, "3000000004", "Mariam", "Nour",
                new DateOnly(2011, 11, 2), Gender.Female, "Salt",
                new DateOnly(2026, 9, 1), "Daughter", StudentStatus.Withdrawn, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedEnrollmentsAsync(CancellationToken cancellationToken)
        {
            Student ahmad = await _context.Students.SingleAsync(
                s => s.NationalId == "3000000001", cancellationToken);

            Student sara = await _context.Students.SingleAsync(
                s => s.NationalId == "3000000002", cancellationToken);

            Student omar = await _context.Students.SingleAsync(
                s => s.NationalId == "3000000003", cancellationToken);

            Student mariam = await _context.Students.SingleAsync(
                s => s.NationalId == "3000000004", cancellationToken);

            Section currentSectionA = await _context.Sections.SingleAsync(
                s => s.AcademicYear.Name == "2026-2027" && s.GradeLevel == 10 && s.Name == "A",
                cancellationToken);

            Section currentSectionB = await _context.Sections.SingleAsync(
                s => s.AcademicYear.Name == "2026-2027" && s.GradeLevel == 10 && s.Name == "B",
                cancellationToken);

            Section previousSection = await _context.Sections.SingleAsync(
                s => s.AcademicYear.Name == "2025-2026" && s.GradeLevel == 9 && s.Name == "A",
                cancellationToken);

            Employee principal = await _context.Employees.SingleAsync(
                e => e.NationalId == "1000000001", cancellationToken);

            await GetOrCreateEnrollmentAsync(
                ahmad.Id, currentSectionA.Id, new DateOnly(2026, 9, 1),
                EnrollmentStatus.Active, null, null, null, cancellationToken);

            await GetOrCreateEnrollmentAsync(
                sara.Id, currentSectionA.Id, new DateOnly(2026, 9, 1),
                EnrollmentStatus.Active, null, null, null, cancellationToken);

            await GetOrCreateEnrollmentAsync(
                omar.Id, previousSection.Id, new DateOnly(2025, 9, 1),
                EnrollmentStatus.Completed, 86.50m, ResultStatus.Passed,
                principal.Id, cancellationToken,
                new DateTime(2026, 6, 30, 12, 0, 0, DateTimeKind.Utc));

            // Sara has a completed previous-year enrollment with a failed result,
            // followed by her current active enrollment.
            await GetOrCreateEnrollmentAsync(
                sara.Id, previousSection.Id, new DateOnly(2025, 9, 1),
                EnrollmentStatus.Completed, 47.00m, ResultStatus.Failed,
                principal.Id, cancellationToken,
                new DateTime(2026, 6, 30, 12, 0, 0, DateTimeKind.Utc));

            await GetOrCreateEnrollmentAsync(
                mariam.Id, currentSectionB.Id, new DateOnly(2026, 9, 1),
                EnrollmentStatus.Withdrawn, null, null, null, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedClassSubjectsAndAssessmentsAsync(CancellationToken cancellationToken)
        {
            List<ClassSubject> classSubjects = await _context.ClassSubjects
                .Include(cs => cs.Subject)
                .Where(cs => cs.Section.AcademicYear.Name == "2026-2027" &&
                             cs.Section.GradeLevel == 10 &&
                             cs.Section.Name == "A")
                .ToListAsync(cancellationToken);

            foreach (ClassSubject classSubject in classSubjects)
            {
                await GetOrCreateAssessmentAsync(
                    classSubject.Id, "Quiz 1", AssessmentType.Quiz,
                    20m, 20m, new DateOnly(2026, 10, 15), cancellationToken);

                await GetOrCreateAssessmentAsync(
                    classSubject.Id, "Assignment 1", AssessmentType.Assignment,
                    30m, 30m, new DateOnly(2026, 11, 10), cancellationToken);

                await GetOrCreateAssessmentAsync(
                    classSubject.Id, "Midterm Exam", AssessmentType.Exam,
                    50m, 50m, new DateOnly(2026, 12, 5), cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedGradesAndAttendanceAsync(CancellationToken cancellationToken)
        {
            Employee mathTeacher = await _context.Employees.SingleAsync(
                e => e.NationalId == "1000000002", cancellationToken);

            Employee englishTeacher = await _context.Employees.SingleAsync(
                e => e.NationalId == "1000000003", cancellationToken);

            List<ClassSubject> classSubjects = await _context.ClassSubjects
                .Include(cs => cs.Subject)
                .Where(cs => cs.Section.AcademicYear.Name == "2026-2027" &&
                             cs.Section.GradeLevel == 10 &&
                             cs.Section.Name == "A")
                .ToListAsync(cancellationToken);

            Student ahmad = await _context.Students.SingleAsync(
                s => s.NationalId == "3000000001", cancellationToken);

            Student sara = await _context.Students.SingleAsync(
                s => s.NationalId == "3000000002", cancellationToken);

            Enrollment ahmadEnrollment = await _context.Enrollments.SingleAsync(
                e => e.StudentId == ahmad.Id && e.SectionId == classSubjects[0].SectionId,
                cancellationToken);

            Enrollment saraEnrollment = await _context.Enrollments.SingleAsync(
                e => e.StudentId == sara.Id && e.SectionId == classSubjects[0].SectionId,
                cancellationToken);

            foreach (ClassSubject classSubject in classSubjects)
            {
                List<Assessment> assessments = await _context.Assessments
                    .Where(a => a.ClassSubjectId == classSubject.Id)
                    .OrderBy(a => a.AssessmentDate)
                    .ToListAsync(cancellationToken);

                decimal[] ahmadScores = classSubject.Subject.Code switch
                {
                    "MATH101" => new[] { 18m, 27m, 43m },
                    "ENG101" => new[] { 16m, 26m, 40m },
                    _ => new[] { 19m, 28m, 45m }
                };

                decimal[] saraScores = classSubject.Subject.Code switch
                {
                    "MATH101" => new[] { 12m, 20m, 31m },
                    "ENG101" => new[] { 18m, 25m, 44m },
                    _ => new[] { 15m, 22m, 35m }
                };

                for (int i = 0; i < assessments.Count; i++)
                {
                    await GetOrCreateGradeAsync(
                        assessments[i].Id, ahmadEnrollment.Id, ahmadScores[i],
                        classSubject.EmployeeId, cancellationToken);

                    await GetOrCreateGradeAsync(
                        assessments[i].Id, saraEnrollment.Id, saraScores[i],
                        classSubject.EmployeeId, cancellationToken);
                }
            }

            AttendanceStatus[] attendanceStatuses =
            {
                AttendanceStatus.Present,
                AttendanceStatus.Present,
                AttendanceStatus.Late,
                AttendanceStatus.Absent
            };

            DateOnly[] attendanceDates =
            {
                new(2026, 11, 30),
                new(2026, 12, 1),
                new(2026, 12, 2),
                new(2026, 12, 3)
            };

            for (int i = 0; i < attendanceDates.Length; i++)
            {
                await GetOrCreateAttendanceAsync(
                    ahmadEnrollment.Id, attendanceDates[i], attendanceStatuses[i],
                    mathTeacher.Id, cancellationToken);

                await GetOrCreateAttendanceAsync(
                    saraEnrollment.Id, attendanceDates[i],
                    i == 0 ? AttendanceStatus.Excused : attendanceStatuses[i],
                    englishTeacher.Id, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedInstallmentsAndPaymentsAsync(CancellationToken cancellationToken)
        {
            Enrollment ahmadEnrollment = await _context.Enrollments
                .SingleAsync(
                     e => e.Student.NationalId == "3000000001" &&
                         e.Status == EnrollmentStatus.Active,
                    cancellationToken);

            Enrollment saraEnrollment = await _context.Enrollments
                .SingleAsync(
                    e => e.Student.NationalId == "3000000002" &&
                         e.Status == EnrollmentStatus.Active,
                    cancellationToken);

            Employee accountant = await _context.Employees.SingleAsync(
                e => e.NationalId == "1000000004", cancellationToken);

            Installment ahmadPaid = await GetOrCreateInstallmentAsync(
                ahmadEnrollment.Id, 1, 200m, new DateOnly(2026, 10, 1),
                InstallmentStatus.Paid, cancellationToken);

            Installment ahmadPartial = await GetOrCreateInstallmentAsync(
                ahmadEnrollment.Id, 2, 200m, new DateOnly(2026, 11, 1),
                InstallmentStatus.PartiallyPaid, cancellationToken);

            await GetOrCreateInstallmentAsync(
                ahmadEnrollment.Id, 3, 200m, new DateOnly(2026, 12, 1),
                InstallmentStatus.Overdue, cancellationToken);

            Installment saraPartial = await GetOrCreateInstallmentAsync(
                saraEnrollment.Id, 1, 200m, new DateOnly(2027, 1, 1),
                InstallmentStatus.PartiallyPaid, cancellationToken);

            await GetOrCreateInstallmentAsync(
                saraEnrollment.Id, 2, 200m, new DateOnly(2027, 2, 1),
                InstallmentStatus.Pending, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await GetOrCreatePaymentAsync(
                ahmadPaid.Id, 200m, new DateTime(2026, 9, 25, 10, 0, 0, DateTimeKind.Utc),
                PaymentMethod.Cash, accountant.Id, cancellationToken);

            await GetOrCreatePaymentAsync(
                ahmadPartial.Id, 75m, new DateTime(2026, 10, 30, 10, 0, 0, DateTimeKind.Utc),
                PaymentMethod.BankTransfer, accountant.Id, cancellationToken);

            await GetOrCreatePaymentAsync(
                saraPartial.Id, 50m, new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
                PaymentMethod.Card, accountant.Id, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task<Employee> GetOrCreateEmployeeAsync(
            string nationalId, string firstName, string lastName, string phoneNumber,
            DateOnly hireDate, Gender gender, EmployeePosition position,
            string? specialization, CancellationToken cancellationToken)
        {
            Employee? employee = await _context.Employees
                .SingleOrDefaultAsync(e => e.NationalId == nationalId, cancellationToken);

            if (employee != null)
            {
                return employee;
            }

            employee = new Employee
            {
                NationalId = nationalId,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                HireDate = hireDate,
                Gender = gender,
                Position = position,
                Specialization = specialization,
                IsActive = true
            };

            _context.Employees.Add(employee);
            return employee;
        }

        private async Task GetOrCreateUserAsync(
            Employee employee, string userName, string email, UserRole role,
            string password, bool isActive, CancellationToken cancellationToken)
        {
            User? user = await _context.Users
                .SingleOrDefaultAsync(u => u.UserName == userName, cancellationToken);

            if (user != null)
            {
                if (user.EmployeeId != employee.Id)
                {
                    throw new InvalidOperationException(
                        $"The seeded username '{userName}' is already linked to a different employee.");
                }

                return;
            }

            user = new User
            {
                EmployeeId = employee.Id,
                UserName = userName,
                Email = email,
                Role = role,
                IsActive = isActive
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            _context.Users.Add(user);
        }

        private async Task<AcademicYear> GetOrCreateAcademicYearAsync(
            string name, DateOnly startDate, DateOnly endDate,
            AcademicPeriodStatus status, CancellationToken cancellationToken)
        {
            AcademicYear? year = await _context.AcademicYears
                .SingleOrDefaultAsync(y => y.Name == name, cancellationToken);

            if (year != null) return year;

            year = new AcademicYear
            {
                Name = name,
                StartDate = startDate,
                EndDate = endDate,
                Status = status
            };

            _context.AcademicYears.Add(year);
            return year;
        }

        private async Task<Semester> GetOrCreateSemesterAsync(
            int academicYearId, string name, DateOnly startDate, DateOnly endDate,
            AcademicPeriodStatus status, CancellationToken cancellationToken)
        {
            Semester? semester = await _context.Semesters.SingleOrDefaultAsync(
                s => s.AcademicYearId == academicYearId && s.Name == name,
                cancellationToken);

            if (semester != null) return semester;

            semester = new Semester
            {
                AcademicYearId = academicYearId,
                Name = name,
                StartDate = startDate,
                EndDate = endDate,
                Status = status
            };

            _context.Semesters.Add(semester);
            return semester;
        }

        private async Task<Section> GetOrCreateSectionAsync(
            int academicYearId, string name, int gradeLevel, string hall,
            int capacity, CancellationToken cancellationToken)
        {
            Section? section = await _context.Sections.SingleOrDefaultAsync(
                s => s.AcademicYearId == academicYearId &&
                     s.GradeLevel == gradeLevel &&
                     s.Name == name,
                cancellationToken);

            if (section != null) return section;

            section = new Section
            {
                AcademicYearId = academicYearId,
                Name = name,
                GradeLevel = gradeLevel,
                Hall = hall,
                Capacity = capacity
            };

            _context.Sections.Add(section);
            return section;
        }

        private async Task<Subject> GetOrCreateSubjectAsync(
            string code, string name, CancellationToken cancellationToken)
        {
            Subject? subject = await _context.Subjects
                .SingleOrDefaultAsync(s => s.Code == code, cancellationToken);

            if (subject != null) return subject;

            subject = new Subject { Code = code, Name = name };
            _context.Subjects.Add(subject);
            return subject;
        }

        private async Task<ClassSubject> GetOrCreateClassSubjectAsync(
            int subjectId, int sectionId, int semesterId, int employeeId,
            CancellationToken cancellationToken)
        {
            ClassSubject? classSubject = await _context.ClassSubjects.SingleOrDefaultAsync(
                cs => cs.SubjectId == subjectId &&
                      cs.SectionId == sectionId &&
                      cs.SemesterId == semesterId,
                cancellationToken);

            if (classSubject != null) return classSubject;

            classSubject = new ClassSubject
            {
                SubjectId = subjectId,
                SectionId = sectionId,
                SemesterId = semesterId,
                EmployeeId = employeeId
            };

            _context.ClassSubjects.Add(classSubject);
            return classSubject;
        }

        private async Task<Guardian> GetOrCreateGuardianAsync(
            string nationalId, string firstName, string lastName,
            string phoneNumber, Gender gender, CancellationToken cancellationToken)
        {
            Guardian? guardian = await _context.Guardians
                .SingleOrDefaultAsync(g => g.NationalId == nationalId, cancellationToken);

            if (guardian != null) return guardian;

            guardian = new Guardian
            {
                NationalId = nationalId,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Gender = gender
            };

            _context.Guardians.Add(guardian);
            return guardian;
        }

        private async Task<Student> GetOrCreateStudentAsync(
            int guardianId, string nationalId, string firstName, string lastName,
            DateOnly dateOfBirth, Gender gender, string address, DateOnly admissionDate,
            string guardianRelationship, StudentStatus status,
            CancellationToken cancellationToken)
        {
            Student? student = await _context.Students
                .SingleOrDefaultAsync(s => s.NationalId == nationalId, cancellationToken);

            if (student != null) return student;

            student = new Student
            {
                GuardianId = guardianId,
                NationalId = nationalId,
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dateOfBirth,
                Gender = gender,
                Address = address,
                AdmissionDate = admissionDate,
                GuardianRelationship = guardianRelationship,
                Status = status
            };

            _context.Students.Add(student);
            return student;
        }

        private async Task<Enrollment> GetOrCreateEnrollmentAsync(
            int studentId, int sectionId, DateOnly enrollmentDate,
            EnrollmentStatus status, decimal? finalAverage, ResultStatus? resultStatus,
            int? approvedByEmployeeId, CancellationToken cancellationToken,
            DateTime? approvedAt = null)
        {
            Enrollment? enrollment = await _context.Enrollments.SingleOrDefaultAsync(
                e => e.StudentId == studentId && e.SectionId == sectionId,
                cancellationToken);

            if (enrollment != null) return enrollment;

            enrollment = new Enrollment
            {
                StudentId = studentId,
                SectionId = sectionId,
                EnrollmentDate = enrollmentDate,
                Status = status,
                FinalAverage = finalAverage,
                ResultStatus = resultStatus,
                ApprovedByEmployeeId = approvedByEmployeeId,
                ApprovedAt = approvedAt
            };

            _context.Enrollments.Add(enrollment);
            return enrollment;
        }

        private async Task<Assessment> GetOrCreateAssessmentAsync(
            int classSubjectId, string title, AssessmentType type,
            decimal maxScore, decimal weight, DateOnly assessmentDate,
            CancellationToken cancellationToken)
        {
            Assessment? assessment = await _context.Assessments.SingleOrDefaultAsync(
                a => a.ClassSubjectId == classSubjectId && a.Title == title,
                cancellationToken);

            if (assessment != null) return assessment;

            assessment = new Assessment
            {
                ClassSubjectId = classSubjectId,
                Title = title,
                Type = type,
                MaxScore = maxScore,
                Weight = weight,
                AssessmentDate = assessmentDate
            };

            _context.Assessments.Add(assessment);
            return assessment;
        }

        private async Task GetOrCreateGradeAsync(
            int assessmentId, int enrollmentId, decimal score,
            int enteredByEmployeeId, CancellationToken cancellationToken)
        {
            bool exists = await _context.Grades.AnyAsync(
                g => g.AssessmentId == assessmentId && g.EnrollmentId == enrollmentId,
                cancellationToken);

            if (exists) return;

            _context.Grades.Add(new Grade
            {
                AssessmentId = assessmentId,
                EnrollmentId = enrollmentId,
                Score = score,
                EnteredByEmployeeId = enteredByEmployeeId,
                EnteredAt = new DateTime(2026, 12, 6, 9, 0, 0, DateTimeKind.Utc)
            });
        }

        private async Task GetOrCreateAttendanceAsync(
            int enrollmentId, DateOnly attendanceDate, AttendanceStatus status,
            int recordedByEmployeeId, CancellationToken cancellationToken)
        {
            bool exists = await _context.Attendances.AnyAsync(
                a => a.EnrollmentId == enrollmentId && a.AttendanceDate == attendanceDate,
                cancellationToken);

            if (exists) return;

            _context.Attendances.Add(new Attendance
            {
                EnrollmentId = enrollmentId,
                AttendanceDate = attendanceDate,
                Status = status,
                RecordedByEmployeeId = recordedByEmployeeId
            });
        }

        private async Task<Installment> GetOrCreateInstallmentAsync(
            int enrollmentId, int installmentNumber, decimal amount,
            DateOnly dueDate, InstallmentStatus status,
            CancellationToken cancellationToken)
        {
            Installment? installment = await _context.Installments.SingleOrDefaultAsync(
                i => i.EnrollmentId == enrollmentId &&
                     i.InstallmentNumber == installmentNumber,
                cancellationToken);

            if (installment != null) return installment;

            installment = new Installment
            {
                EnrollmentId = enrollmentId,
                InstallmentNumber = installmentNumber,
                Amount = amount,
                DueDate = dueDate,
                Status = status
            };

            _context.Installments.Add(installment);
            return installment;
        }

        private async Task GetOrCreatePaymentAsync(
            int installmentId, decimal amount, DateTime paymentDate,
            PaymentMethod paymentMethod, int receivedByEmployeeId,
            CancellationToken cancellationToken)
        {
            bool exists = await _context.Payments.AnyAsync(
                p => p.InstallmentId == installmentId &&
                     p.Amount == amount &&
                     p.PaymentDate == paymentDate,
                cancellationToken);

            if (exists) return;

            _context.Payments.Add(new Payment
            {
                InstallmentId = installmentId,
                Amount = amount,
                PaymentDate = paymentDate,
                PaymentMethod = paymentMethod,
                ReceivedByEmployeeId = receivedByEmployeeId
            });
        }
    }
}