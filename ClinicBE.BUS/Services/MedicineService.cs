using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Medicine;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class MedicineService
    {
        private readonly MedicineRepository _repoMedicine;
        public MedicineService
            (
                MedicineRepository repoMedicine
            )
        {
            _repoMedicine = repoMedicine;
        }

        public async Task<APIResponsePagination<MedicineSearchResponseDTO>> SearchAsync(MedicineSearchRequestDTO data)
        {
            var response = new APIResponsePagination<MedicineSearchResponseDTO>();
            try
            {
                var query = _repoMedicine.GetAll();

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.Code.Contains(data.Keyword)
                    || x.Name.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.Name)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new MedicineSearchResponseDTO()
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                    })
                    .ToListAsync();

                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<MedicineGetByIdResponseDTO>> GetByIdAsync(MedicineGetByIdRequestDTO data)
        {
            var response = new APIResponse<MedicineGetByIdResponseDTO>();
            try
            {
                var medicine = await _repoMedicine.GetByIdAsync(data.Id);

                if (medicine == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new MedicineGetByIdResponseDTO();

                Utils.ObjectMapping(result, medicine);

                response.Data = result;
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<MedicineCreateResponseDTO>> CreateAsync(MedicineCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<MedicineCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }


                var medicine = new Medicine();

                medicine.Code = data.Code;
                medicine.Name = data.Name;
                medicine.Description = data.Description;

                await _repoMedicine.AddAsync(medicine, userId);
                _repoMedicine.SaveChanges();

                response.Data = new MedicineCreateResponseDTO()
                {
                    Id = medicine.Id
                };
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.CreateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.CreateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> UpdateAsync(MedicineUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicine = await _repoMedicine.GetByIdAsync(data.Id);

                if (medicine == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                medicine.Code = data.Code;
                medicine.Name = data.Name;
                medicine.Description = data.Description;

                _repoMedicine.Update(medicine);
                await _repoMedicine.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(MedicineDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoMedicine.DeleteById(data.Id, userId);
                await _repoMedicine.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }
    }
}
