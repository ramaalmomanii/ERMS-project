namespace ERMS.API.Models
{
    public class ApiErrorResponse
    {
        public bool Sucess { get; set; }

        public ApiError Error { get; set; } = new();


    }

    public class ApiError
    {
        public String Code { get; set; } = null!;
        public String Message { get; set; } = null!;

    }
}
