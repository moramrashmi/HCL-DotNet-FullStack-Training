
namespace HttpResponseHandler.Exceptions
{
    public class NotImplementedException : ServerErrorException
    {
        public NotImplementedException(string requestUrl)
            : base(501, "Not Implemented", requestUrl,
                "Requested functionality is not supported by the server.")
        {
        }
    }
}
