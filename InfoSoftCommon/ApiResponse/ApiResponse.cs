using System.Net;

namespace InfoSoftCommon.ApiResponses
{
        public class ApiResponse<T>
        {
            public HttpStatusCode? ResponseCode { get; set; }
            public bool Success { get; set; }
            public T? Data { get; set; }
            public string? Message { get; set; }
            public int TotalCount { get; set; }
        }
}
