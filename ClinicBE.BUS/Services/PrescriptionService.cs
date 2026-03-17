using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Prescription;
using ClinicBE.Core.DTOs.Entities.PrescriptionMedicine;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using ClinicBE.BUS.Reports;
using DevExpress.XtraReports.UI;
using System.IO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicBE.BUS.Services
{
    public class PrescriptionService
    {
        private readonly PrescriptionRepository _repoPrescription;
        private readonly PrescriptionMedicineRepository _repoPrescriptionMedicine;

        public PrescriptionService(PrescriptionRepository repoPrescription, PrescriptionMedicineRepository repoPrescriptionMedicine)
        {
            _repoPrescription = repoPrescription;
            _repoPrescriptionMedicine = repoPrescriptionMedicine;
        }

        public async Task<APIResponsePagination<PrescriptionSearchResponseDTO>> SearchAsync(PrescriptionSearchRequestDTO data)
        {
            var response = new APIResponsePagination<PrescriptionSearchResponseDTO>();
            try
            {
                var query = _repoPrescription.GetAll();
                if (!string.IsNullOrEmpty(data.Keyword))
                {
                    query = query.Where(x => x.Description.Contains(data.Keyword));
                }
                if (data.DoctorId != null && data.DoctorId != Guid.Empty)
                {
                    query = query.Where(x => x.DoctorId == data.DoctorId);
                }
                if (data.PatientId != null && data.PatientId != Guid.Empty)
                {
                    query = query.Where(x => x.PatientId == data.PatientId);
                }
                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data = await query.OrderByDescending(x => x.CreatedOn)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new PrescriptionSearchResponseDTO
                    {
                        Id = x.Id,
                        MedicalRecordId = x.MedicalRecordId,
                        PatientId = x.PatientId,
                        DoctorId = x.DoctorId,
                        Description = x.Description,
                        CreatedOn = x.CreatedOn
                    }).ToListAsync();
                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
            }
            return response;
        }

        public async Task<APIResponse<PrescriptionGetByIdResponseDTO>> GetByIdAsync(PrescriptionGetByIdRequestDTO data)
        {
            var response = new APIResponse<PrescriptionGetByIdResponseDTO>();
            try
            {
                var prescription = await _repoPrescription.GetAll().Include(x => x.PrescriptionMedicines).FirstOrDefaultAsync(x => x.Id == data.Id);
                if (prescription == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                var result = new PrescriptionGetByIdResponseDTO();
                Utils.ObjectMapping(result, prescription);
                result.PrescriptionMedicines = prescription.PrescriptionMedicines.Select(pm => new PrescriptionMedicineGetByIdResponseDTO
                {
                    Id = pm.Id,
                    MedicineId = pm.MedicineId,
                    Dosage = pm.Dosage,
                    Frequency = pm.Frequency,
                    DurationDays = pm.DurationDays,
                    Description = pm.Description
                }).ToList();
                response.Data = result;
                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
            }
            return response;
        }

        public async Task<APIResponse<PrescriptionCreateResponseDTO>> CreateAsync(PrescriptionCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<PrescriptionCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var prescription = new Prescription
                {
                    MedicalRecordId = data.MedicalRecordId,
                    PatientId = data.PatientId,
                    DoctorId = data.DoctorId,
                    Description = data.Description
                };
                await _repoPrescription.AddAsync(prescription, userId);
                await _repoPrescription.SaveChangesAsync();
                foreach (var pm in data.PrescriptionMedicines)
                {
                    var prescriptionMedicine = new PrescriptionMedicine
                    {
                        PrescriptionId = prescription.Id,
                        MedicineId = pm.MedicineId,
                        Dosage = pm.Dosage,
                        Frequency = pm.Frequency,
                        DurationDays = pm.DurationDays,
                        Description = pm.Description
                    };
                    await _repoPrescriptionMedicine.AddAsync(prescriptionMedicine, userId);
                }
                await _repoPrescriptionMedicine.SaveChangesAsync();
                response.Data = new PrescriptionCreateResponseDTO { Id = prescription.Id };
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.CreateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.CreateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> UpdateAsync(PrescriptionUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var prescription = await _repoPrescription.GetByIdAsync(data.Id);
                if (prescription == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                prescription.MedicalRecordId = data.MedicalRecordId;
                prescription.PatientId = data.PatientId;
                prescription.DoctorId = data.DoctorId;
                prescription.Description = data.Description;
                _repoPrescription.Update(prescription);
                await _repoPrescription.SaveChangesAsync();
                var existingDetails = _repoPrescriptionMedicine.GetAll().Where(x => x.PrescriptionId == prescription.Id).ToList();
                var requestDetails = data.PrescriptionMedicines;
                foreach (var detailDto in requestDetails)
                {
                    if (detailDto.Id.HasValue)
                    {
                        var existingDetail = existingDetails.FirstOrDefault(x => x.Id == detailDto.Id.Value);
                        if (existingDetail != null)
                        {
                            existingDetail.MedicineId = detailDto.MedicineId;
                            existingDetail.Dosage = detailDto.Dosage;
                            existingDetail.Frequency = detailDto.Frequency;
                            existingDetail.DurationDays = detailDto.DurationDays;
                            existingDetail.Description = detailDto.Description;
                            _repoPrescriptionMedicine.Update(existingDetail);
                        }
                    }
                    else
                    {
                        var newDetail = new PrescriptionMedicine
                        {
                            PrescriptionId = prescription.Id,
                            MedicineId = detailDto.MedicineId,
                            Dosage = detailDto.Dosage,
                            Frequency = detailDto.Frequency,
                            DurationDays = detailDto.DurationDays,
                            Description = detailDto.Description
                        };
                        await _repoPrescriptionMedicine.AddAsync(newDetail, userId);
                    }
                }
                var requestDetailIds = requestDetails.Where(d => d.Id.HasValue && d.Id != null).Select(d => d.Id!.Value).ToHashSet();
                foreach (var existingDetail in existingDetails)
                {
                    if (!requestDetailIds.Contains(existingDetail.Id))
                    {
                        _repoPrescriptionMedicine.DeleteById(existingDetail.Id, userId);
                    }
                }
                await _repoPrescriptionMedicine.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(PrescriptionDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                _repoPrescription.DeleteById(data.Id, userId);
                await _repoPrescription.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }
        public byte[] PrintReport(Guid prescriptionId)
        {
            if (prescriptionId == Guid.Empty)
                return null;

            var report = new rptPrescription(_repoPrescription)
            {
                prescriptionId = prescriptionId
            };

            using (var ms = new MemoryStream())
            {
                report.ExportToPdf(ms);
                return ms.ToArray();
            }
        }
    }
}
