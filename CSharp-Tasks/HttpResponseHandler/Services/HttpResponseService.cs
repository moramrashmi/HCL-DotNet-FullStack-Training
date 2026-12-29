
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        private static int totalRequests = 0;
        private static int successfulResponses = 0;
        private static int redirectionResponses = 0;
        private static int clientErrors = 0;
        private static int serverErrors = 0;

        private static List<string> requestHistory = new();

        // Process HTTP Status Codes
        public ApiResponse HandleResponse(int statusCode, string requestUrl)
        {
            totalRequests++;

            try
            {
                switch (statusCode)
                {
                    // 2xx Success
                    case 200:
                        successfulResponses++;
                        return CreateResponse(200, "OK",
                            "Request processed successfully.",
                            new { Message = "Profile retrieved successfully." });

                    case 201:
                        successfulResponses++;
                        return CreateResponse(201, "Created",
                            "Resource created successfully.",
                            new { Message = "New resource created." });

                    case 202:
                        successfulResponses++;
                        return CreateResponse(202, "Accepted",
                            "Request accepted for processing.");

                    case 204:
                        successfulResponses++;
                        return CreateResponse(204, "No Content",
                            "Request completed without content.");

                    // 3xx Redirection
                    case 301:
                        redirectionResponses++;
                        throw new MovedPermanentlyException(
                            requestUrl, "/api/v2/profile");

                    case 302:
                        redirectionResponses++;
                        throw new FoundRedirectException(
                            requestUrl, "/api/new-location");

                    case 303:
                        redirectionResponses++;
                        throw new SeeOtherException(
                            requestUrl, "/api/result");

                    case 304:
                        redirectionResponses++;
                        return CreateResponse(304, "Not Modified",
                            "Using previously cached response.",
                            new { Cached = true });

                    case 307:
                        redirectionResponses++;
                        throw new TemporaryRedirectException(
                            requestUrl, "/api/temp-location");

                    case 308:
                        redirectionResponses++;
                        throw new PermanentRedirectException(
                            requestUrl, "/api/permanent-location");

                    // 4xx Client Errors
                    case 400:
                        clientErrors++;
                        throw new BadRequestException(requestUrl);

                    case 401:
                        clientErrors++;
                        throw new UnauthorizedException(requestUrl);

                    case 403:
                        clientErrors++;
                        throw new ForbiddenException(requestUrl);

                    case 404:
                        clientErrors++;
                        throw new NotFoundException(requestUrl);

                    case 405:
                        clientErrors++;
                        throw new MethodNotAllowedException(requestUrl);

                    case 408:
                        clientErrors++;
                        throw new RequestTimeoutException(requestUrl);

                    case 409:
                        clientErrors++;
                        throw new ConflictException(requestUrl);

                    case 422:
                        clientErrors++;
                        throw new UnprocessableContentException(requestUrl);

                    case 429:
                        clientErrors++;
                        throw new TooManyRequestsException(requestUrl);

                    // 5xx Server Errors
                    case 500:
                        serverErrors++;
                        throw new InternalServerErrorException(requestUrl);

                    case 501:
                        serverErrors++;
                        throw new HttpResponseHandler.Exceptions.NotImplementedException(requestUrl);

                    case 502:
                        serverErrors++;
                        throw new BadGatewayException(requestUrl);

                    case 503:
                        serverErrors++;
                        throw new ServiceUnavailableException(requestUrl);

                    case 504:
                        serverErrors++;
                        throw new GatewayTimeoutException(requestUrl);

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(statusCode),
                            "Unsupported HTTP status code.");
                }
            }
            finally
            {
                requestHistory.Add(
                    $"Status: {statusCode}, URL: {requestUrl}, Time: {DateTime.Now}");

                Console.WriteLine("\nRequest execution completed.");
                Console.WriteLine($"Request timestamp: {DateTime.Now}");
                Console.WriteLine($"Total processed requests: {totalRequests}");
            }
        }

        // Create API Response
        private ApiResponse CreateResponse(
            int code,
            string name,
            string message,
            object? data = null)
        {
            return new ApiResponse(
                code, name, message, data, DateTime.Now);
        }

        // Required Service Methods

        public void ProcessRequest()
        {
            Console.WriteLine("Request processing started.");
        }

        public void ValidateRequest()
        {
            Console.WriteLine("Request validation completed.");
        }

        public void ValidateRequest(string requestData)
        {
            if (string.IsNullOrWhiteSpace(requestData))
                throw new BadRequestException("/api/users/register");

            Console.WriteLine("Request data validation successful.");
        }

        public void AuthenticateUser()
        {
            Console.WriteLine("User authentication completed.");
        }

        public void AuthenticateUser(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new UnauthorizedException("/api/users/login");

            Console.WriteLine("User authenticated successfully.");
        }

        public void AuthorizeUser()
        {
            Console.WriteLine("User authorization completed.");
        }

        public void AuthorizeUser(string userRole)
        {
            if (userRole != "Admin")
                throw new ForbiddenException("/api/admin");

            Console.WriteLine("Admin access granted.");
        }

        public void FindResource()
        {
            Console.WriteLine("Resource search completed.");
        }

        public void FindResource(int resourceId)
        {
            if (resourceId <= 0)
                throw new NotFoundException("/api/resources/" + resourceId);

            Console.WriteLine($"Resource {resourceId} found.");
        }

        public void RedirectRequest()
        {
            Console.WriteLine("Redirect request processed.");
        }

        public void RedirectRequest(string method, int statusCode)
        {
            if (statusCode == 307 || statusCode == 308)
            {
                Console.WriteLine(
                    $"Redirect status: {statusCode}. HTTP method {method} is preserved.");
            }
            else
            {
                Console.WriteLine(
                    $"Redirect status: {statusCode}. Redirect processed.");
            }
        }

        public void DisplayResponse(ApiResponse response)
        {
            Console.WriteLine(response.ToString());
        }

        // Registration Scenario: Duplicate Email and Invalid Fields
        public void RegisterUser(string email, string name)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(name))
            {
                throw new UnprocessableContentException(
                    "/api/users/register");
            }

            if (email == "existing@example.com")
            {
                throw new ConflictException(
                    "/api/users/register");
            }

            Console.WriteLine("User registered successfully.");
        }

        // Request History
        public void DisplayHistory()
        {
            Console.WriteLine("\n========== REQUEST HISTORY ==========");

            foreach (string item in requestHistory)
            {
                Console.WriteLine(item);
            }

            if (requestHistory.Count == 0)
                Console.WriteLine("No requests found.");
        }

        // Response Statistics using Named Tuple
        public static (
            int TotalRequests,
            int SuccessfulResponses,
            int RedirectionResponses,
            int ClientErrors,
            int ServerErrors
        ) GetResponseStatistics()
        {
            return (
                totalRequests,
                successfulResponses,
                redirectionResponses,
                clientErrors,
                serverErrors
            );
        }
    }
}
