namespace ClinicBE.Core.DTOs.Base.APIResponse
{
    public class APIResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class APIResponse<T> : APIResponse
    {
        public T? Data { get; set; }
    }
}
