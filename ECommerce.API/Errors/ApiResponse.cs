namespace ECommerce.API.Errors
{
    public class ApiResponse
    {
        public int?StatusCode { get; set; }
        public string? ErrorMessage { get; set; }

        public ApiResponse(int? statusCode,string? errorMessage=null)
        {
          StatusCode = statusCode;
            ErrorMessage = errorMessage ?? GetfaultMessageForStatusCode(statusCode);
        }
        private string? GetfaultMessageForStatusCode(int? statusCode)
        {
            return statusCode switch
            {
                400 => "Bad request",
                401 => "UnAuthorized",            
                404 => "Not Found",
                500 => "Internal Server Error",
               _ => null
            };
        }
    }
}
