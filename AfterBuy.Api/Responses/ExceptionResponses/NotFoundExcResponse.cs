using System.ComponentModel;

namespace AfterBuy.Api.Responses.ExceptionResponses
{
    public class NotFoundExcResponse
    {
        [DefaultValue(false)]
        public bool Success { get; set; } = false;

        public object? Data { get; set; } = null;

        public NotFoundError ErrorData { get; set; } = new();

        public class NotFoundError
        {
            [DefaultValue(404)]
            public int ErrorCode { get; set; } = 404;

            [DefaultValue("Not found")]
            public string Message { get; set; } = "Not found";
        }
    }
}
