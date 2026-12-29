namespace HttpResponseHandler.Exceptions
{
    public class NotFoundException : ClientErrorException
    {
        public NotFoundException(string requestUrl)
            : base(404, "Not Found", requestUrl,
                "Requested resource does not exist.")
        {
        }
    }
}