namespace ClinicBE.Core.DTOs.Base
{
    public interface IPaginationRequestDTOBase
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
