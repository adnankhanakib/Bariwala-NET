namespace Bariwala.BLL
{
    // Thrown by the services when a business rule is broken.
    // The status code tells the API which HTTP response to send.
    public class AppException : Exception
    {
        public int StatusCode { get; }
        public AppException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
