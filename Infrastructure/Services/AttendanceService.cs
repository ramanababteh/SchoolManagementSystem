using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Attendance;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        public async Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto, int recordedByEmployeeId, CancellationToken cancellationToken = default)
        {
            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(dto.EnrollmentId, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {dto.EnrollmentId} was not found.");
            }

            if (enrollment.Status != EnrollmentStatus.Active)
            {
                throw new ConflictException("Attendance can only be recorded for active enrollments.");
            }

            DateOnly attendanceDate = dto.AttendanceDate!.Value;

            if (attendanceDate < enrollment.EnrollmentDate)
            {
                throw new ConflictException("Attendance date cannot be before the enrollment date.");
            }

            if (attendanceDate > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ConflictException("Attendance date cannot be in the future.");
            }

            bool attendanceExists = await _unitOfWork.Attendances.ExistsAsync(dto.EnrollmentId, attendanceDate, cancellationToken);

            if (attendanceExists)
            {
                throw new ConflictException("Attendance has already been recorded for this enrollment on this date.");
            }

            Attendance attendance = dto.ToEntity(recordedByEmployeeId);

            _unitOfWork.Attendances.Add(attendance);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return attendance.ToDto();
        }

        public async Task<AttendanceDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Attendance? attendance = await _unitOfWork.Attendances.GetByIdAsync(id, cancellationToken);

            if (attendance == null)
            {
                throw new NotFoundException($"Attendance with ID {id} was not found.");
            }

            return attendance.ToDto();
        }

        public async Task<PagedResult<AttendanceDto>> GetPagedAsync(AttendanceQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Attendance> result = await _unitOfWork.Attendances.GetPagedAsync(parameters, cancellationToken);

            List<AttendanceDto> attendances = result.Items.Select(attendance => attendance.ToDto()).ToList();

            return PagedResult<AttendanceDto>.Create(attendances, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }
    }
}
