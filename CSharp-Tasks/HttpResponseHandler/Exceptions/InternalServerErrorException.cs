
namespace HttpResponseHandler.Exceptions
{
    public class InternalServerErrorException : ServerErrorException
    {
        public InternalServerErrorException(string requestUrl)
            : base(500, "Internal Server Error", requestUrl,
                "Unexpected server failure.")
        {
        }
    }
}
