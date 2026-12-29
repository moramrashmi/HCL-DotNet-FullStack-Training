namespace HttpResponseHandler.Exceptions
{
    public class MethodNotAllowedException : ClientErrorException
    {
        public MethodNotAllowedException(string requestUrl)
            : base(405, "Method Not Allowed", requestUrl,
                "Unsupported HTTP request method.")
        {
        }
    }
}