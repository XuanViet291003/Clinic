using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class ConsultationMeetingTypeRepository : RepositoryBase<ConsultationMeetingType>
    {
        public ConsultationMeetingTypeRepository(ClinicDbContext context) : base(context) { }
    }
}
