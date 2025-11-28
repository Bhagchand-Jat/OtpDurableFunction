using System.Net;
using Microsoft.Azure.Functions.Worker.Http;
using Durable_Function.Models.Responses;

namespace OtpDurableFunction.Utilities
    {
    public static class HttpResponseHelper
        {
        public static async Task<HttpResponseData> BuildError(
            HttpRequestData req,
            string error,
            string message = "Validation failed",
            HttpStatusCode statusCode = HttpStatusCode.BadRequest)
            {
            var response = req.CreateResponse(statusCode);

            await response.WriteAsJsonAsync(new ErrorResponse
                {
                Success = false,
                Message = message,
                Error = error
                });

            return response;
            }

        public static async Task<HttpResponseData> BuildSuccess<T>(
            HttpRequestData req,
            T data,
            string message = "Success",
            HttpStatusCode statusCode = HttpStatusCode.OK)
            {
            var response = req.CreateResponse(statusCode);

            await response.WriteAsJsonAsync(new SuccessResponse<T>
                {
                Success = true,
                Message = message,
                Data = data
                });

            return response;
            }
        }
    }
