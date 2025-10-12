using emp.Application.DTOs;
using emp.Application.Interface.Repositories;
using emp.Application.Interface.Services;
using emp.Domain.Data;

namespace emp.Application.Service
{
    public class EducationService(IEducationRepository _educationRepository) : IEducationService
    {
        public async Task<BaseResponse<Guid>> CreateEducation(CreateEducationDTO education)
        {

            var newEducation = new Education
            {
                SchoolName = education.SchoolName,
                EmployeeId = education.EmployeeId,
                Degree = education.Degree,
                FieldOfStudy = education.FieldOfStudy,
                Grade = education.Grade,

            };

            var result = await _educationRepository.CreateEducation(newEducation);
            if (result)
            {
                return new BaseResponse<Guid>
                {
                    Successful = true,
                    Message = "Education record created successfully",
                    Data = newEducation.Id
                };
            }

            return new BaseResponse<Guid>
            {
                Successful = false,
                Message = "Failed to create education record"
            };
        }

        public async Task<BaseResponse<EducationDTO>> GetEducationById(Guid id)
        {
            var education = await _educationRepository.GetEducationById(id);
            if (education == null)
            {
                return new BaseResponse<EducationDTO>
                {
                    Successful = false,
                    Message = "Education record not found"
                };
            }

            var dto = new EducationDTO
            {
                Id = education.Id,

                SchoolName = education.SchoolName,
                Degree = education.Degree,
                FieldOfStudy = education.FieldOfStudy,
                Grade = education.Grade,
            };

            return new BaseResponse<EducationDTO>
            {
                Successful = true,
                Message = "Education record retrieved successfully",
                Data = dto
            };
        }

        public async Task<BaseResponse<List<EducationDTO>>> GetAllEducations()
        {
            var educations = await _educationRepository.GetAllEducation();
            if (educations == null || !educations.Any())
            {
                return new BaseResponse<List<EducationDTO>>
                {
                    Successful = false,
                    Message = "No education records found"
                };
            }

            var dtos = educations.Select(e => new EducationDTO
            {
                Id = e.Id,
                EmployeeId = e.EmployeeId,
                SchoolName = e.SchoolName,
                Degree = e.Degree,
                FieldOfStudy = e.FieldOfStudy,
                Grade = e.Grade,
            }).ToList();

            return new BaseResponse<List<EducationDTO>>
            {
                Successful = true,
                Message = "Education records retrieved successfully",
                Data = dtos
            };
        }

        public async Task<BaseResponse<EducationDTO>> UpdateEducation(Guid id, CreateEducationDTO education)
        {
            var updateEducation = await _educationRepository.GetEducationById(id);
            if (updateEducation == null)
            {
                return new BaseResponse<EducationDTO>
                {
                    Successful = false,
                    Message = "Education record not found"
                };
            }

            updateEducation.SchoolName = education.SchoolName;
            updateEducation.EmployeeId = education.EmployeeId;
            updateEducation.Degree = education.Degree;
            updateEducation.FieldOfStudy = education.FieldOfStudy;
            updateEducation.Grade = education.Grade;

            var updated = await _educationRepository.UpdateEducation(updateEducation);

            return new BaseResponse<EducationDTO>
            {
                Successful = true,
                Message = "Education record updated successfully",
                Data = new EducationDTO
                {
                    Id = updated.Id,
                    SchoolName = updated.SchoolName,
                    Degree = updated.Degree,
                    FieldOfStudy = updated.FieldOfStudy,
                    Grade = updated.Grade,
                }
            };
        }

        public async Task<BaseResponse<EducationDTO>> DeleteEducation(Guid id)
        {
            var education = await _educationRepository.GetEducationById(id);
            if (education == null)
            {
                return new BaseResponse<EducationDTO>
                {
                    Successful = false,
                    Message = "Education record not found"
                };
            }

            var result = await _educationRepository.DeleteEducation(id);
            if (result)
            {
                return new BaseResponse<EducationDTO>
                {
                    Successful = true,
                    Message = "Education record deleted successfully"
                };
            }

            return new BaseResponse<EducationDTO>
            {
                Successful = false,
                Message = "Failed to delete education record"
            };
        }

        public async Task<BaseResponse<List<EducationDTO>>> GetEducationByEmployeeId(Guid employeeId)
        {
            var educations = await _educationRepository.GetEducationByEmployeeId(employeeId);
            if (educations == null || !educations.Any())
            {
                return new BaseResponse<List<EducationDTO>>
                {
                    Successful = false,
                    Message = "No education records found for this employee"
                };
            }

            var dtos = educations.Select(e => new EducationDTO
            {
                Id = e.Id,
                EmployeeId = e.EmployeeId,
                SchoolName = e.SchoolName,
                Degree = e.Degree,
                FieldOfStudy = e.FieldOfStudy,
                Grade = e.Grade,
            }).ToList();

            return new BaseResponse<List<EducationDTO>>
            {
                Successful = true,
                Message = "Education records retrieved successfully",
                Data = dtos
            };
        }

    }
}

       
