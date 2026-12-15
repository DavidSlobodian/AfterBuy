using System.ComponentModel;

namespace AfterBuy.Api.Responses.ExceptionResponses
{
    public class UnauthorizedExcResponse
    {
        [DefaultValue(false)]
        public bool Success { get; set; } = false;

        public object? Data { get; set; } = null;

        public UnauthorizedError ErrorData { get; set; } = new();

        public class UnauthorizedError
        {
            [DefaultValue(401)]
            public int ErrorCode { get; set; } = 401;

            [DefaultValue("Unauthorized")]
            public string Message { get; set; } = "Unauthorized";
        }
    }
}
