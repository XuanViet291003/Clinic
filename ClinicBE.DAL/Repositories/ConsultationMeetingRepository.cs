using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class ConsultationMeetingRepository : RepositoryBase<ConsultationMeeting>
    {
        public ConsultationMeetingRepository(ClinicDbContext context) : base(context) { }

        public IQueryable<ConsultationMeeting> GetByConsultationId(Guid consultationId, bool active = true, bool tracking = true)
        {
            return GetAll(active, tracking).Where(x => x.ConsultationId == consultationId);
        }
    }
}
