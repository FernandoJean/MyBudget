namespace MyBudget.Presentation.Api.Responses
{
    /// <summary>
    /// Standardized API error response.
    /// </summary>
    public sealed class ApiErrorResponse
    {
        /// <summary>
        /// Type of the exception.
        /// </summary>
        public string Type { get; set; } = null!;

        /// <summary>
        /// Exception message.
        /// </summary>
        public string Message { get; set; } = null!;

        /// <summary>
        /// HTTP status code associated with the error.
        /// </summary>
        public int StatusCode { get; set; }
    }
}