using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.Application.Common
{

    public class Result<T>
    {
        public T? Data { get; set; }
        public List<T>? List { get; set; }
        public string Message { get; set; } = "";
        public bool Success { get; set; }
        public string? Exception { get; set; }
        public HttpStatusCode StatusCode { get; set; }

        public static Result<T> Ok(
            T data,
            string message = "Operación realizada con éxito",
            HttpStatusCode statusCode = HttpStatusCode.OK)
            => new()
            {
                Data = data,
                Success = true,
                Message = message,
                StatusCode = statusCode
            };

        public static Result<T> OkList(
            List<T> list,
            string message = "Operación realizada con éxito",
            HttpStatusCode statusCode = HttpStatusCode.OK)
            => new()
            {
                List = list,
                Success = true,
                Message = message,
                StatusCode = statusCode
            };

        public static Result<T> Fail(
            string error,
            string? exception = null,
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
            => new()
            {
                Success = false,
                Message = error,
                Exception = exception,
                StatusCode = statusCode
            };
    }

}
