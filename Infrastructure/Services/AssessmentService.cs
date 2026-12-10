using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Assessments;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssessmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AssessmentDto> CreateAsync(CreateAssessmentDto dto, CancellationToken cancellationToken = default)
        {
            ClassSubject? classSubject = await _unitOfWork.ClassSubjects.GetByIdAsync(dto.ClassSubjectId, cancellationToken);

            if (classSubject == null)
            {
                throw new NotFoundException($"ClassSubject with ID {dto.ClassSubjectId} was not found.");
            }

            decimal totalWeight = await _unitOfWork.Assessments.GetTotalWeightAsync(dto.ClassSubjectId, cancellationToken: cancellationToken);

            if (totalWeight + dto.Weight > 100)
            {
                throw new ConflictException("The total assessment weights for a class subject cannot exceed 100%.");
            }

            Assessment assessment = dto.ToEntity();

            _unitOfWork.Assessments.Add(assessment);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return assessment.ToDto();
        }

        public async Task<AssessmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Assessment? assessment = await _unitOfWork.Assessments.GetByIdAsync(id, cancellationToken);

            if (assessment == null)
            {
                throw new NotFoundException($"Assessment with ID {id} was not found.");
            }

            return assessment.ToDto();
        }

        public async Task<PagedResult<AssessmentDto>> GetPagedAsync(AssessmentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Assessment> result = await _unitOfWork.Assessments.GetPagedAsync(parameters, cancellationToken);

            List<AssessmentDto> assessments = result.Items.Select(assessment => assessment.ToDto()).ToList();

            return PagedResult<AssessmentDto>.Create(assessments, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<AssessmentDto> UpdateAsync(int id, UpdateAssessmentDto dto, CancellationToken cancellationToken = default)
        {
            Assessment? assessment = await _unitOfWork.Assessments.GetByIdAsync(id, cancellationToken);

            if (assessment == null)
            {
                throw new NotFoundException($"Assessment with ID {id} was not found.");
            }

            decimal totalWeight = await _unitOfWork.Assessments.GetTotalWeightAsync(assessment.ClassSubjectId, id, cancellationToken);

            if (totalWeight + dto.Weight > 100)
            {
                throw new ConflictException("The total assessment weights for a class subject cannot exceed 100%.");
            }

            if (dto.MaxScore < assessment.MaxScore)
            {
                bool hasGradesAboveScore = await _unitOfWork.Assessments.HasGradesAboveScoreAsync(id, dto.MaxScore, cancellationToken);

                if (hasGradesAboveScore)
                {
                    throw new ConflictException("MaxScore cannot be lower than an existing grade.");
                }
            }

            assessment.UpdateEntity(dto);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return assessment.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Assessment? assessment = await _unitOfWork.Assessments.GetByIdAsync(id, cancellationToken);

            if (assessment == null)
            {
                throw new NotFoundException($"Assessment with ID {id} was not found.");
            }

            bool hasGrades = await _unitOfWork.Assessments.HasGradesAsync(id, cancellationToken);

            if (hasGrades)
            {
                throw new ConflictException("Cannot delete an assessment that has grades.");
            }

            _unitOfWork.Assessments.Delete(assessment);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
