namespace ClinicBE.Core.DTOs.Base.APIResponse
{
    public class APIResponsePagination<T> : APIResponse<List<T>>
    {
        public APIResponsePagination()
        {
        }

        public int TotalCount { get; set; }
        public int TotalPage => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPage;
    }
}
