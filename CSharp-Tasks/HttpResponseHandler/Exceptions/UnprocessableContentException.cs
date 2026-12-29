namespace HttpResponseHandler.Exceptions
{
    public class UnprocessableContentException : ClientErrorException
    {
        public UnprocessableContentException(string requestUrl)
            : base(422, "Unprocessable Content", requestUrl,
                "Request format is valid but field values are invalid.")
        {
        }
    }
}