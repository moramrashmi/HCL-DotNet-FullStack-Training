
using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;

HttpResponseService service = new HttpResponseService();
bool running = true;

while (running)
{
    Console.WriteLine("\n==================================");
    Console.WriteLine("   HTTP RESPONSE HANDLER SYSTEM");
    Console.WriteLine("==================================");
    Console.WriteLine("1. Successful Response");
    Console.WriteLine("2. Redirection Response");
    Console.WriteLine("3. Client-Side Error");
    Console.WriteLine("4. Server-Side Error");
    Console.WriteLine("5. Custom HTTP Status Code");
    Console.WriteLine("6. Request History");
    Console.WriteLine("7. Response Statistics");
    Console.WriteLine("8. Exit");
    Console.WriteLine("9. Authentication Test");
    Console.WriteLine("10. Authorization Test");
    Console.WriteLine("11. Resource Search");
    Console.WriteLine("12. User Registration");
    Console.Write("\nEnter choice: ");

    try
    {
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                ProcessCode(service, 200);
                break;

            case "2":
                Console.Write("Enter redirect code (301,302,303,304,307,308): ");
                ProcessCode(service, ReadCode());
                break;

            case "3":
                Console.Write("Enter client error code: ");
                ProcessCode(service, ReadCode());
                break;

            case "4":
                Console.Write("Enter server error code: ");
                ProcessCode(service, ReadCode());
                break;

            case "5":
                Console.Write("Enter custom status code: ");
                ProcessCode(service, ReadCode());
                break;

            case "6":
                service.DisplayHistory();
                break;

            case "7":
                var stats = HttpResponseService.GetResponseStatistics();
                Console.WriteLine($"\nTotal Requests: {stats.TotalRequests}");
                Console.WriteLine($"Successful: {stats.SuccessfulResponses}");
                Console.WriteLine($"Redirections: {stats.RedirectionResponses}");
                Console.WriteLine($"Client Errors: {stats.ClientErrors}");
                Console.WriteLine($"Server Errors: {stats.ServerErrors}");
                break;

            case "8":
                running = false;
                Console.WriteLine("Thank you! Application closed.");
                break;

            case "9":
                Console.Write("Enter token (blank for missing token): ");
                service.AuthenticateUser(Console.ReadLine());
                break;

            case "10":
                Console.Write("Enter role (Admin/User): ");
                service.AuthorizeUser(Console.ReadLine() ?? "");
                break;

            case "11":
                Console.Write("Enter resource ID: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                    throw new ArgumentException("Invalid resource ID.");
                service.FindResource(id);
                break;

            case "12":
                Console.Write("Enter email: ");
                string email = Console.ReadLine() ?? "";
                Console.Write("Enter name: ");
                string name = Console.ReadLine() ?? "";
                service.RegisterUser(email, name);
                break;

            default:
                Console.WriteLine("Invalid menu option.");
                break;
        }
    }
    catch (UnauthorizedException ex) when (ex.StatusCode == 401)
    {
        Console.WriteLine($"AUTHENTICATION ERROR: {ex.Message}");
    }
    catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
    {
        Console.WriteLine($"RATE LIMIT ERROR: {ex.Message}");
    }
    catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
    {
        Console.WriteLine($"SERVICE ERROR: {ex.Message}");
    }
    catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
    {
        Console.WriteLine($"TIMEOUT ERROR: {ex.Message}");
    }
    catch (RedirectionException ex)
    {
        Console.WriteLine($"REDIRECTION: {ex.StatusName}");
        Console.WriteLine($"Original URL: {ex.RequestUrl}");
        Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
        Console.WriteLine(ex.Message);
    }
    catch (ClientErrorException ex)
    {
        Console.WriteLine($"CLIENT ERROR {ex.StatusCode}: {ex.Message}");
    }
    catch (ServerErrorException ex)
    {
        Console.WriteLine($"SERVER ERROR {ex.StatusCode}: {ex.Message}");
    }
    catch (HttpResponseException ex)
    {
        Console.WriteLine($"HTTP ERROR: {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"INVALID STATUS: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex.Message}");
    }
}

static int ReadCode()
{
    if (int.TryParse(Console.ReadLine(), out int code))
        return code;

    throw new ArgumentException("Enter a valid numeric status code.");
}

static void ProcessCode(HttpResponseService service, int code)
{
    try
    {
        service.ProcessRequest();
        service.ValidateRequest();

        ApiResponse response = service.HandleResponse(
            code, "/api/users/profile");

        service.DisplayResponse(response);
    }
    catch (HttpResponseException)
    {
        Console.WriteLine("Passing exception to main handler.");
        throw;
    }
    finally
    {
        Console.WriteLine("Request processing finished.");
    }
}
