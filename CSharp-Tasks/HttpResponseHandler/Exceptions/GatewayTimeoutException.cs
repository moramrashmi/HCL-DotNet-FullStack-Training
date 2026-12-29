
namespace HttpResponseHandler.Exceptions
{
    public class GatewayTimeoutException : ServerErrorException
    {
        public GatewayTimeoutException(string requestUrl)
            : base(504, "Gateway Timeout", requestUrl,
                "Upstream server did not respond within the time limit.")
        {
        }
    }
}
