namespace HttpResponseHandler.Exceptions
{
    public class SeeOtherException : RedirectionException
    {
        public SeeOtherException(string requestUrl, string redirectUrl)
            : base(303, "See Other", requestUrl, redirectUrl,
                "Retrieve the resource from the new location.")
        {
        }
    }
}